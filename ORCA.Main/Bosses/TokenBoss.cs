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

public class TokenBoss(DatabaseBoss db, DiscordLinkBoss lk, NetworkingBoss nw, Splatnet3Info splatnet3Info)
{
    private readonly DatabaseBoss _db = db;
    private readonly DiscordLinkBoss _lk = lk;
    private readonly NetworkingBoss _nw = nw;
    private readonly Splatnet3Info _splatnet3Info = splatnet3Info;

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
        var state = await GetStateAsync(userId, dmChannel);

        await EnsureSessionTokenAsync(state);

        return state.Tokens.SessionToken!;
    }

    public async Task<string> GetIdToken(ulong userId, DMChannel dmChannel)
    {
        var state = await GetStateAsync(userId, dmChannel);

        await EnsureIdToken(state);
        await SaveStateAsync(state);

        return state.Tokens.IdToken!;
    }

    public async Task<string> GetAccessToken(ulong userId, DMChannel dmChannel)
    {
        var state = await GetStateAsync(userId, dmChannel);

        await EnsureAccessToken(state);
        await SaveStateAsync(state);

        return state.Tokens.AccessToken!;
    }

    public async Task<string> GetNsaTokenAsync(ulong userId, DMChannel dmChannel, Session session)
    {
        var state = await GetStateAsync(userId, dmChannel);

        await EnsureNsaTokenAsync(state, session);
        await SaveStateAsync(state);

        return state.Tokens.NsaToken!;
    }

    public async Task<string> GetBulletTokenAsync(ulong userId, DMChannel dmChannel, Session session)
    {
        var state = await GetStateAsync(userId, dmChannel);

        await EnsureBulletTokenAsync(state, session);
        await SaveStateAsync(state);

        return state.Tokens.BulletToken!;
    }


    private async Task EnsureSessionTokenAsync(TokenState state)
    {
        if (string.IsNullOrEmpty(state.Tokens.SessionToken))
        {
            await _lk.DeleteLinkAsync(state.UserId, state.DmChannel);
            throw new AccountExceptions.SessionTokenMissing();
        }

        if (JwtUtil.IsTokenExpired(state.Tokens.SessionToken))
        {
            await _lk.DeleteLinkAsync(state.UserId, state.DmChannel);
            throw new AccountExceptions.SessionTokenExpired();
        }
    }

    private async Task EnsureIdToken(TokenState state)
    {
        if (string.IsNullOrEmpty(state.Tokens.IdToken) || JwtUtil.IsTokenExpired(state.Tokens.IdToken))
        {
            await EnsureSessionTokenAsync(state);
            await RefreshSecondaryTokensAsync(state);
        }
    }

    private async Task EnsureAccessToken(TokenState state)
    {
        if (string.IsNullOrEmpty(state.Tokens.AccessToken) || JwtUtil.IsTokenExpired(state.Tokens.AccessToken))
        {
            await EnsureSessionTokenAsync(state);
            await RefreshSecondaryTokensAsync(state);
        }
    }

    private async Task EnsureNsaTokenAsync(TokenState state, Session session)
    {
        if (string.IsNullOrEmpty(state.Tokens.NsaToken) || JwtUtil.IsTokenExpired(state.Tokens.NsaToken))
        {
            await EnsureIdToken(state);
            await RefreshNsaTokenAsync(state, session);
        }
    }

    private async Task EnsureBulletTokenAsync(TokenState state, Session session)
    {
        if (string.IsNullOrEmpty(state.Tokens.BulletToken) ||
            (ulong)DateTimeOffset.UtcNow.AddSeconds(5).ToUnixTimeSeconds() >= state.UserInfo.BulletTokenExpTime)
        {
            await EnsureNsaTokenAsync(state, session);
            await RefreshBulletTokenAsync(state, session);
        }
    }


    private async Task RefreshSecondaryTokensAsync(TokenState state)
    {
        var apiRequest = new ApiToken
        {
            SessionToken = state.Tokens.SessionToken!
        };
        var apiTokens = await _nw.GetApiTokens(apiRequest);

        state.Tokens.IdToken = apiTokens.IdToken;
        state.Tokens.AccessToken = apiTokens.AccessToken;
    }

    private async Task RefreshNsaTokenAsync(TokenState state, Session session)
    {
        var requestId = Guid.NewGuid();
        var nsaRequest = new AccountLogin
        {
            IdToken = state.Tokens.IdToken!,
            UnixTimestampSec = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            RequestId = requestId.ToString(),
            AttestationToken = session.GenerateAttestationToken(GenMethod.H1, state.Tokens.IdToken!, requestId)
        };
        var nsaResult = await _nw.GetNsaToken(nsaRequest, session);

        state.UserInfo.NintendoId = nsaResult.User.Id;
        state.UserInfo.NsaId = nsaResult.User.NsaId;

        state.UserInfo.Country = nsaResult.NaUser.Country;
        state.UserInfo.Language = nsaResult.NaUser.Language;

        state.Tokens.NsaToken = nsaResult.WebApiServerCredential.NsaToken;
    }

    private async Task RefreshBulletTokenAsync(TokenState state, Session session)
    {
        var requestId = Guid.NewGuid();
        var wsTokenRequest = new WebServiceToken
        {
            AccountLoginToken = state.Tokens.NsaToken!,
            ServiceId = _splatnet3Info.AppletId,
            RequestId = requestId,
            UnixTimestampSec = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            AttestationToken = session.GenerateAttestationToken(GenMethod.H2, state.Tokens.NsaToken!, requestId)
        };
        var wsResponse = await _nw.GetWebServiceToken(wsTokenRequest, session);

        var btRequest = new BulletToken
        {
            GameWebToken = wsResponse.GameWebToken,
            Locale = state.UserInfo.Language
        };
        var btResponse = await _nw.GetBulletToken(btRequest);

        state.Tokens.BulletToken = btResponse.BulletToken;
        state.UserInfo.BulletTokenExpTime = (ulong)DateTimeOffset.UtcNow.AddHours(2).ToUnixTimeSeconds();
    }


    private sealed class TokenState(ulong userId, DMChannel dmChannel, DMStore tokens, UserInfo uInfo)
    {
        public readonly ulong UserId = userId;
        public readonly DMChannel DmChannel = dmChannel;

        public DMStore Tokens { get; } = tokens with { };
        public UserInfo UserInfo { get; } = uInfo with { };

        private readonly DMStore _ogTokens = tokens;
        private readonly UserInfo _ogUserInfo = uInfo;

        public bool TokensChanged => Tokens != _ogTokens;
        public bool UserInfoChanged => UserInfo != _ogUserInfo;
    }

    private async Task<TokenState> GetStateAsync(ulong userId, DMChannel dmChannel)
    {
        var userInfo = _db.GetUserInfo(userId);
        var tokens = await _lk.GetStoreAsync(dmChannel, userInfo);

        return new TokenState(userId, dmChannel, tokens, userInfo);
    }

    private async Task SaveStateAsync(TokenState state)
    {
        if (state.TokensChanged)
        {
            await _lk.SetStoreAsync(state.DmChannel, state.Tokens, state.UserInfo);
        }

        if (state.UserInfoChanged)
        {
            _db.SetUserInfo(state.UserId, state.UserInfo);
        }
    }
}
