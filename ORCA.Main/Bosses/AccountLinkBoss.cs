using NetCord;
using NetCord.Rest;
using NSA.Network.Core.Accounts.Connect.v1;
using ORCA.Main.Exceptions;
using ORCA.Main.Extensions;
using ORCA.Main.Models;
using System.Security.Cryptography;

namespace ORCA.Main.Bosses;

public class AccountLinkBoss(DatabaseBoss db)
{
    private readonly DatabaseBoss _db = db;

    public bool HasLink(ulong userId) => _db.TokenDB.TryGet(userId, out _);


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

    public void SaveLoginMessageId(ulong userId, ulong messageId)
    {
        _db.LoginMessageDB.Upsert(userId, messageId);
    }

    public string GetLoginVerifier(ulong userId)
    {
        if (!_db.AuthVerifierDB.TryGet(userId, out string verifier))
        {
            throw new AccountExceptions.AuthVerifierMissing();
        }

        return verifier;
    }

    public async Task SaveLinkAsync(ulong userId, DMChannel dmChannel, string? sessionToken)
    {
        await DeleteLoginMessageAsync(userId, dmChannel);

        var tokenMsg = await dmChannel.SendMessageAsync(new MessageProperties { Content = "TokenMessage" });

        _db.TokenDB.Upsert(userId, tokenMsg.Id);
        _db.AuthVerifierDB.ForceDelete(userId);

        var aesKey = RandomNumberGenerator.GetBytes(32);
        _db.KeyDB.Upsert(userId, aesKey);

        await SaveTokensAsync(dmChannel, new DMTokens
        {
            SessionToken = sessionToken,
            MessageId = tokenMsg.Id,
            AesKey = aesKey
        });
    }

    public async Task DeleteLinkAsync(ulong userId, DMChannel dmChannel)
    {
        if (_db.LoginMessageDB.TryGet(userId, out ulong loginMsgId))
        {
            await dmChannel.TryDeleteMessage(loginMsgId);
            _db.LoginMessageDB.ForceDelete(userId);
        }

        if (_db.TokenDB.TryGet(userId, out ulong tokenMsgId))
        {
            await dmChannel.TryDeleteMessage(tokenMsgId);
            _db.TokenDB.ForceDelete(userId);
        }

        _db.AuthVerifierDB.ForceDelete(userId);
        _db.KeyDB.ForceDelete(userId);
    }


    internal Task<DMTokens> LoadTokensAsync(ulong userId, DMChannel dmChannel)
    {
        if (!_db.TokenDB.TryGet(userId, out ulong tokenMsgId))
        {
            throw new AccountExceptions.SessionTokenMissing();
        }

        if (!_db.KeyDB.TryGet(userId, out Memory<byte> aesKey))
        {
            throw new AccountExceptions.AesKeyMissing();
        }

        return dmChannel.GetUserTokens(tokenMsgId, aesKey);
    }

    internal Task SaveTokensAsync(DMChannel dmChannel, DMTokens tokens) => dmChannel.SetUserTokens(tokens);


    private async Task DeleteLoginMessageAsync(ulong userId, DMChannel dmChannel)
    {
        if (_db.LoginMessageDB.TryGet(userId, out ulong loginMsgId))
        {
            _db.LoginMessageDB.ForceDelete(userId);
            await dmChannel.TryDeleteMessage(loginMsgId);
        }
    }
}
