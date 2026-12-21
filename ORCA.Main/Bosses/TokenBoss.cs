using NetCord;
using NSA.Network.Core.Accounts.Connect.v1;
using NSA.Network.Core.Api;
using NSA.Network.Core.Api.v4;
using NSA.Security.Core;
using NSA.Security.Core.Attestation.Constants;
using ORCA.Main.Exceptions;
using ORCA.Main.Models;
using ORCA.Main.Util;
using static System.Collections.Specialized.BitVector32;

namespace ORCA.Main.Bosses;

public class TokenBoss(DatabaseBoss db, DiscordLinkBoss lk, NetworkingBoss nw)
{
    private readonly DatabaseBoss _db = db;
    private readonly DiscordLinkBoss _lk = lk;
    private readonly NetworkingBoss _nw = nw;

    public async Task<string> ExchangeSessionCode(ulong userId, string tokenCode)
    {
        var verifier = _db.GetLoginVerifier(userId);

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
        var (tokens, _) = await EnsureSessionTokenAsync(userId, dmChannel);

        return tokens.SessionToken!;
    }

    public async Task<string> GetIdToken(ulong userId, DMChannel dmChannel)
    {
        var (tokens, userInfo) = await EnsureIdToken(userId, dmChannel);
        await _lk.SetStoreAsync(dmChannel, tokens, userInfo);

        return tokens.IdToken!;
    }

    public async Task<string> GetAccessToken(ulong userId, DMChannel dmChannel)
    {
        var (tokens, userInfo) = await EnsureAccessToken(userId, dmChannel);
        await _lk.SetStoreAsync(dmChannel, tokens, userInfo);

        return tokens.AccessToken!;
    }

    public async Task<string> GetNsaTokenAsync(ulong userId, DMChannel dmChannel, Session session)
    {
        var (tokens, userInfo) = await EnsureNsaTokenAsync(userId, dmChannel, session);
        await _lk.SetStoreAsync(dmChannel, tokens, userInfo);

        return tokens.NsaToken!;
    }

    public async Task<string> GetBulletTokenAsync(ulong userId, DMChannel dmChannel, Session session)
    {
        var (tokens, userInfo) = await EnsureBulletTokenAsync(userId, dmChannel, session);
        await _lk.SetStoreAsync(dmChannel, tokens, userInfo);
        _db.SetUserInfo(userId, userInfo);

        return tokens.BulletToken!;
    }


    private async Task<(DMStore Tokens, UserInfo UserInfo)> EnsureSessionTokenAsync(ulong userId, DMChannel dmChannel)
    {
        var userInfo = _db.GetUserInfo(userId);
        var tokens = await _lk.GetStoreAsync(dmChannel, userInfo);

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

        return (tokens, userInfo);
    }

    private async Task<(DMStore Tokens, UserInfo UserInfo)> EnsureIdToken(ulong userId, DMChannel dmChannel)
    {
        var (tokens, userInfo) = await EnsureSessionTokenAsync(userId, dmChannel);

        if (string.IsNullOrEmpty(tokens.IdToken) || JwtUtil.IsTokenExpired(tokens.IdToken))
        {
            await RefreshSecondaryTokensAsync(tokens);
        }

        return (tokens, userInfo);
    }

    private async Task<(DMStore Tokens, UserInfo UserInfo)> EnsureAccessToken(ulong userId, DMChannel dmChannel)
    {
        var (tokens, userInfo) = await EnsureSessionTokenAsync(userId, dmChannel);

        if (string.IsNullOrEmpty(tokens.AccessToken) || JwtUtil.IsTokenExpired(tokens.AccessToken))
        {
            await RefreshSecondaryTokensAsync(tokens);
        }

        return (tokens, userInfo);
    }

    private async Task<(DMStore Tokens, UserInfo UserInfo)> EnsureNsaTokenAsync(ulong userId, DMChannel dmChannel, Session session)
    {
        var (tokens, userInfo) = await EnsureIdToken(userId, dmChannel);

        if (string.IsNullOrEmpty(tokens.NsaToken) || JwtUtil.IsTokenExpired(tokens.NsaToken))
        {
            await RefreshNsaTokenAsync(tokens, userInfo, session);
        }

        return (tokens, userInfo);
    }

    private async Task<(DMStore Tokens, UserInfo UserInfo)> EnsureBulletTokenAsync(ulong userId, DMChannel dmChannel, Session session)
    {
        var (tokens, userInfo) = await EnsureNsaTokenAsync(userId, dmChannel, session);

        if (string.IsNullOrEmpty(tokens.BulletToken) ||
            (ulong)DateTimeOffset.UtcNow.AddSeconds(5).ToUnixTimeSeconds() >= userInfo.BulletTokenExpTime)
        {
            await RefreshBulletTokenAsync(tokens, userInfo, session);
        }

        return (tokens, userInfo);
    }


    private async Task RefreshSecondaryTokensAsync(DMStore tokens)
    {
        var apiRequest = new ApiToken
        {
            SessionToken = tokens.SessionToken!
        };
        var apiTokens = await _nw.GetApiTokens(apiRequest);

        tokens.IdToken = apiTokens.IdToken;
        tokens.AccessToken = apiTokens.AccessToken;
    }

    private async Task RefreshNsaTokenAsync(DMStore tokens, UserInfo userInfo, Session session)
    {
        var requestId = Guid.NewGuid();
        var nsaRequest = new AccountLogin
        {
            IdToken = tokens.IdToken!,
            UnixTimestampSec = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            RequestId = requestId.ToString(),
            AttestationToken = session.GenerateAttestationToken(GenMethod.H1, tokens.IdToken!, requestId)
        };
        var nsaResult = await _nw.GetNsaToken(nsaRequest, session);

        userInfo.NintendoId = nsaResult.User.Id;
        userInfo.NsaId = nsaResult.User.NsaId;

        userInfo.Country = nsaResult.NaUser.Country;
        userInfo.Language = nsaResult.NaUser.Language;

        tokens.NsaToken = nsaResult.WebApiServerCredential.NsaToken;
    }

    private async Task RefreshBulletTokenAsync(DMStore tokens, UserInfo userInfo, Session session)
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
        userInfo.BulletTokenExpTime = (ulong)DateTimeOffset.UtcNow.AddHours(2).ToUnixTimeSeconds();
    }
}
