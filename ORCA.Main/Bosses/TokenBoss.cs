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

public class TokenBoss(DiscordLinkBoss links, NetworkingBoss nw)
{
    private readonly DiscordLinkBoss _lk = links;
    private readonly NetworkingBoss _nw = nw;

    public async Task<string> ExchangeSessionCode(ulong userId, string tokenCode)
    {
        var verifier = _lk.GetLoginVerifier(userId);

        // Get a Session Token from Nintendo.
        var request = new ApiSessionToken
        {
            SessionTokenCode = tokenCode,
            SessionTokenCodeVerifier = verifier
        };
        var sessionTokenResult = await _nw.GetSessionToken(request);

        return sessionTokenResult.SessionToken!;
    }

    public async Task<string> GetSessionToken(ulong userId, DMChannel dmChannel)
    {
        var tokens = await EnsureSessionTokenAsync(userId, dmChannel);

        return tokens.SessionToken!;
    }

    public async Task<string> GetNsaTokenAsync(ulong userId, DMChannel dmChannel, Session session)
    {
        var tokens = await EnsureNsaTokenAsync(userId, dmChannel, session);
        await _lk.SetStoreAsync(dmChannel, tokens);

        return tokens.NsaToken!;
    }

    public async Task<string> GetBulletTokenAsync(ulong userId, DMChannel dmChannel, Session session)
    {
        var tokens = await EnsureBulletTokenAsync(userId, dmChannel, session);
        await _lk.SetStoreAsync(dmChannel, tokens);

        return tokens.BulletToken!;
    }


    private async Task<DMStore> EnsureSessionTokenAsync(ulong userId, DMChannel dmChannel)
    {
        var tokens = await _lk.GetStoreAsync(userId, dmChannel);

        if (string.IsNullOrEmpty(tokens.SessionToken))
        {
            await _lk.DeleteLinkAsync(userId, dmChannel);
            throw new AccountExceptions.SessionTokenMissing();
        }

        if (JwtUtil.IsTokenExpired(tokens.SessionToken))
        {
            await _lk.DeleteLinkAsync(userId, dmChannel);
            throw new AccountExceptions.SessionTokenExpired();
        }

        return tokens;
    }

    private async Task<DMStore> EnsureNsaTokenAsync(ulong userId, DMChannel dmChannel, Session session)
    {
        var tokens = await EnsureSessionTokenAsync(userId, dmChannel);

        if (string.IsNullOrEmpty(tokens.NsaToken) || JwtUtil.IsTokenExpired(tokens.NsaToken))
        {
            await RefreshNsaTokenAsync(tokens, session);
        }

        return tokens;
    }

    private async Task<DMStore> EnsureBulletTokenAsync(ulong userId, DMChannel dmChannel, Session session)
    {
        var tokens = await EnsureNsaTokenAsync(userId, dmChannel, session);

        if (string.IsNullOrEmpty(tokens.BulletToken) ||
            DateTimeOffset.UtcNow.AddSeconds(5).ToUnixTimeSeconds() >= tokens.BulletTokenExpirationTimestamp)
        {
            await RefreshBulletTokenAsync(tokens, session);
        }

        return tokens;
    }


    private async Task RefreshNsaTokenAsync(DMStore tokens, Session session)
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

    private async Task RefreshBulletTokenAsync(DMStore tokens, Session session)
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
