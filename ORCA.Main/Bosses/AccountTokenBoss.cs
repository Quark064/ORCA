using NetCord;
using NSA.Network.Core.Accounts.Connect.v1;
using NSA.Network.Core.Api;
using NSA.Network.Core.Api.v4;
using NSA.Security.Core;
using NSA.Security.Core.Attestation.Constants;
using ORCA.Main.Exceptions;
using ORCA.Main.Models;
using ORCA.Main.Util;

namespace ORCA.Main.Bosses;

public class AccountTokenBoss(AccountLinkBoss links, NetworkingBoss nw)
{
    private readonly AccountLinkBoss _links = links;
    private readonly NetworkingBoss _nw = nw;

    public async Task<DMTokens> ValidateSessionTokenAsync(ulong userId, DMChannel dmChannel)
    {
        var tokens = await _links.LoadTokensAsync(userId, dmChannel);

        if (string.IsNullOrEmpty(tokens.SessionToken))
        {
            await _links.DeleteLinkAsync(userId, dmChannel);
            throw new AccountExceptions.SessionTokenMissing();
        }

        if (JwtUtil.IsTokenExpired(tokens.SessionToken))
        {
            await _links.DeleteLinkAsync(userId, dmChannel);
            throw new AccountExceptions.SessionTokenExpired();
        }

        return tokens;
    }

    public async Task<DMTokens> ValidateNsaTokenAsync(ulong userId, DMChannel dmChannel, Session session)
    {
        var tokens = await EnsureNsaTokenAsync(userId, dmChannel, session);
        await _links.SaveTokensAsync(dmChannel, tokens);

        return tokens;
    }

    public async Task<DMTokens> ValidateBulletTokenAsync(ulong userId, DMChannel dmChannel, Session session)
    {
        var tokens = await EnsureBulletTokenAsync(userId, dmChannel, session);
        await _links.SaveTokensAsync(dmChannel, tokens);

        return tokens;
    }


    private async Task<DMTokens> EnsureNsaTokenAsync(ulong userId, DMChannel dmChannel, Session session)
    {
        var tokens = await ValidateSessionTokenAsync(userId, dmChannel);

        if (string.IsNullOrEmpty(tokens.NsaToken) || JwtUtil.IsTokenExpired(tokens.NsaToken))
        {
            await RefreshNsaTokenAsync(tokens, session);
        }

        return tokens;
    }

    private async Task<DMTokens> EnsureBulletTokenAsync(ulong userId, DMChannel dmChannel, Session session)
    {
        var tokens = await EnsureNsaTokenAsync(userId, dmChannel, session);

        if (string.IsNullOrEmpty(tokens.BulletToken) ||
            DateTimeOffset.UtcNow.AddSeconds(5).ToUnixTimeSeconds() >= tokens.BulletTokenExpirationTimestamp)
        {
            await RefreshBulletTokenAsync(tokens, session);
        }

        return tokens;
    }


    private async Task RefreshNsaTokenAsync(DMTokens tokens, Session session)
    {
        var apiRequest = new ApiToken
        {
            SessionToken = tokens.SessionToken!
        };
        var apiTokens = await _nw.GetApiTokens(apiRequest);

        var requestId = Guid.NewGuid();
        var nsaRequest = new AccountLogin
        {
            IdToken = apiTokens.IdToken,
            UnixTimestampSec = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            RequestId = requestId.ToString(),
            AttestationToken = session.GenerateAttestationToken(GenMethod.H1, apiTokens.IdToken, requestId)
        };
        var nsaResult = await _nw.GetNsaToken(nsaRequest, session);

        tokens.NsaToken = nsaResult.WebApiServerCredential.NsaToken;
    }

    private async Task RefreshBulletTokenAsync(DMTokens tokens, Session session)
    {
        var requestId = Guid.NewGuid();
        var wsTokenRequest = new WebServiceToken
        {
            AccountLoginToken = tokens.NsaToken!,
            ServiceId = 4834290508791808, // Splatoon 3 Applet ID
            RequestId = requestId,
            UnixTimestampSec = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            AttestationToken = session.GenerateAttestationToken(GenMethod.H2, tokens.NsaToken!, requestId)
        };
        var wsResponse = await _nw.GetWebServiceToken(wsTokenRequest, session);

        var btRequest = new BulletToken
        {
            GameWebToken = wsResponse.GameWebToken
        };
        var btResponse = await _nw.GetBulletToken(btRequest);

        tokens.BulletToken = btResponse.BulletToken;
        tokens.BulletTokenExpirationTimestamp = DateTimeOffset.UtcNow.AddHours(2).ToUnixTimeSeconds();
    }
}
