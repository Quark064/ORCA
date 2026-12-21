using MessagePack;
using NetCord;
using NetCord.Gateway;
using NetCord.Rest;
using NSA.Network.Core.Accounts.Connect.v1;
using ORCA.Main.Exceptions;
using ORCA.Main.Extensions;
using ORCA.Main.Models;
using ORCA.Main.Util;
using System.Security.Cryptography;

namespace ORCA.Main.Bosses;

public class DiscordLinkBoss(DatabaseBoss db)
{
    private readonly DatabaseBoss _db = db;

    public bool HasLink(ulong userId) => _db.HasUserInfo(userId);

    public void SetLoginMessageId(ulong userId, ulong messageId)
    {
        _db.SetLoginMessageId(userId, messageId);
    }

    public async Task<string> GenerateLinkURL(ulong userId, DMChannel dmChannel)
    {
        if (_db.GetLoginMessageId(userId) is ulong loginMessageId)
        {
            _db.DeleteLoginMessageId(userId);
            await dmChannel.TryDeleteMessage(loginMessageId);
        }

        if (HasLink(userId))
        {
            throw new AccountExceptions.UserAlreadyExists();
        }

        var authPair = Authorize.GenerateLoginPair();
        _db.SetLoginVerifier(userId, authPair.Verifier);

        return authPair.URL;
    }

    public async Task SaveLinkAsync(ulong userId, DMChannel dmChannel, string sessionToken)
    {
        if (_db.GetLoginMessageId(userId) is ulong loginMessageId)
        {
            _db.DeleteLoginMessageId(userId);
            await dmChannel.TryDeleteMessage(loginMessageId);
        }

        var tokenMessageId = await CreateTokenMessageAsync(dmChannel);
        var userInfo = new UserInfo
        {
            TokenMessageId = tokenMessageId,
            AesKey = RandomNumberGenerator.GetBytes(32)
        };

        var store = new DMStore { SessionToken = sessionToken };
        await SetStoreAsync(dmChannel, store, userInfo);

        _db.SetUserInfo(userId, userInfo);
        _db.DeleteLoginVerifier(userId);
    }

    public async Task DeleteLinkAsync(ulong userId, DMChannel dmChannel)
    {
        var loginMessageId = _db.GetLoginMessageId(userId);
        if (loginMessageId != null)
        {
            _db.DeleteLoginMessageId(userId);
            await dmChannel.TryDeleteMessage(loginMessageId.Value);
        }

        var userInfo = _db.GetUserInfo(userId);
        await dmChannel.TryDeleteMessage(userInfo.TokenMessageId);

        _db.DeleteUserInfo(userId);
        _db.DeleteLoginVerifier(userId);
    }


    public async Task<ulong> CreateTokenMessageAsync(DMChannel dmChannel)
    {
        var tokenMsg = await dmChannel.SendMessageAsync(new MessageProperties { Content = "TokenMessage" });

        return tokenMsg.Id;
    }

    public async Task<DMStore> GetStoreAsync(DMChannel dmChannel, UserInfo userInfo)
    {
        var tokenMsg = await dmChannel.GetMessageAsync(userInfo.TokenMessageId);
        var tokens = CipherUtil.Decrypt(tokenMsg.Content, userInfo.AesKey);

        return MessagePackSerializer.Deserialize<DMStore>(tokens.AsSpan())!;
    }

    public async Task SetStoreAsync(DMChannel dmChannel, DMStore store, UserInfo userInfo)
    {
        var tokenMsg = await dmChannel.GetMessageAsync(userInfo.TokenMessageId);
        var tokens = MessagePackSerializer.Serialize(store);
        var encryptedTokens = CipherUtil.Encrypt(tokens, userInfo.AesKey);

        await tokenMsg.ModifyAsync(options =>
        {
            options.Content = encryptedTokens;
        });
    }
}
