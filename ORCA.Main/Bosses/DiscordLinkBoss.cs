using NetCord;
using NetCord.Gateway;
using NetCord.Rest;
using NSA.Network.Core.Accounts.Connect.v1;
using ORCA.Main.Exceptions;
using ORCA.Main.Extensions;
using ORCA.Main.Models;
using ORCA.Main.Util;
using System.Security.Cryptography;
using System.Text.Json;

namespace ORCA.Main.Bosses;

public class DiscordLinkBoss(DatabaseBoss db)
{
    private readonly DatabaseBoss _db = db;

    public bool HasLink(ulong userId) => _db.StorageDB.TryGet(userId, out _);


    public async Task<string> GenerateLinkURL(ulong userId, DMChannel dmChannel)
    {
        await DeleteLoginMessageAsync(userId, dmChannel);

        if (HasLink(userId))
        {
            throw new AccountExceptions.UserAlreadyExists();
        }

        var authPair = Authorize.GenerateLoginPair();
        _db.AuthVerifierDB.Upsert(userId, authPair.Verifier);

        return authPair.URL;
    }

    public string GetLoginVerifier(ulong userId)
    {
        if (!_db.AuthVerifierDB.TryGet(userId, out string verifier))
        {
            throw new AccountExceptions.AuthVerifierMissing();
        }

        return verifier;
    }


    public async Task SaveLinkAsync(ulong userId, DMChannel dmChannel, string sessionToken)
    {
        await DeleteLoginMessageAsync(userId, dmChannel);

        var tokenMsg = await dmChannel.SendMessageAsync(new MessageProperties { Content = "TokenMessage" });

        _db.StorageDB.Upsert(userId, tokenMsg.Id);
        _db.AuthVerifierDB.ForceDelete(userId);

        var aesKey = RandomNumberGenerator.GetBytes(32);
        _db.KeyDB.Upsert(userId, aesKey);

        var store = new DMStore()
        {
            Meta = new DMStoreMetadata()
            {
                MessageId = tokenMsg.Id,
                AesKey = aesKey,
            },

            SessionToken = sessionToken
        };

        await SetStoreAsync(dmChannel, store);
    }

    public async Task DeleteLinkAsync(ulong userId, DMChannel dmChannel)
    {
        if (_db.LoginMessageDB.TryGet(userId, out ulong loginMsgId))
        {
            await dmChannel.TryDeleteMessage(loginMsgId);
            _db.LoginMessageDB.ForceDelete(userId);
        }

        if (_db.StorageDB.TryGet(userId, out ulong tokenMsgId))
        {
            await dmChannel.TryDeleteMessage(tokenMsgId);
            _db.StorageDB.ForceDelete(userId);
        }

        _db.AuthVerifierDB.ForceDelete(userId);
        _db.KeyDB.ForceDelete(userId);
    }


    public async Task<DMStore> GetStoreAsync(ulong userId, DMChannel dmChannel)
    {
        if (!_db.StorageDB.TryGet(userId, out ulong tokenMsgId))
        {
            throw new AccountExceptions.SessionTokenMissing();
        }

        if (!_db.KeyDB.TryGet(userId, out Memory<byte> aesKey))
        {
            throw new AccountExceptions.AesKeyMissing();
        }
        
        var tokenMsg = await dmChannel.GetMessageAsync(tokenMsgId);

        var tokens = CipherUtil.Decrypt(tokenMsg.Content, aesKey.ToArray());
        var result = JsonSerializer.Deserialize<DMStore>(tokens)!;

        result.Meta.MessageId = tokenMsgId;
        result.Meta.AesKey = aesKey;

        return result;
    }

    public async Task SetStoreAsync(DMChannel dmChannel, DMStore store)
    {
        var tokenMsg = await dmChannel.GetMessageAsync(store.Meta.MessageId);

        var tokenB64 = CipherUtil.Encrypt
        (
            JsonSerializer.Serialize(store),
            store.Meta.AesKey.ToArray()
        );

        await tokenMsg.ModifyAsync(options =>
        {
            options.Content = tokenB64;
        });
    }


    public void SaveLoginMessageId(ulong userId, ulong messageId)
    {
        _db.LoginMessageDB.Upsert(userId, messageId);
    }

    private async Task DeleteLoginMessageAsync(ulong userId, DMChannel dmChannel)
    {
        if (_db.LoginMessageDB.TryGet(userId, out ulong loginMsgId))
        {
            _db.LoginMessageDB.ForceDelete(userId);
            await dmChannel.TryDeleteMessage(loginMsgId);
        }
    }
}
