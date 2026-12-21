using MessagePack;
using ORCA.Main.Exceptions;
using ORCA.Main.Models;

using ZoneTree;
using ZoneTree.Serializers;

namespace ORCA.Main.Bosses;

public sealed class DatabaseBoss : IDisposable
{
    private readonly IZoneTree<ulong, ulong> LoginMessageDB;
    private readonly IZoneTree<ulong, string> AuthVerifierDB;
    private readonly IZoneTree<ulong, UserInfo> UserInfoDB;

    public DatabaseBoss()
    {
        LoginMessageDB = new ZoneTreeFactory<ulong, ulong>()
            .SetDataDirectory("data/loginMsg")
            .OpenOrCreate();

        AuthVerifierDB = new ZoneTreeFactory<ulong, string>()
            .SetDataDirectory("data/authVerifier")
            .OpenOrCreate();

        UserInfoDB = new ZoneTreeFactory<ulong, UserInfo>()
            .SetDataDirectory("data/userInfo")
            .SetValueSerializer(new UserInfoSerializer())
            .OpenOrCreate();
    }


    public string GetLoginVerifier(ulong userId)
    {
        if (!AuthVerifierDB.TryGet(userId, out string verifier))
        {
            throw new AccountExceptions.AuthVerifierMissing();
        }

        return verifier;
    }

    public void SetLoginVerifier(ulong userId, string verifier)
    {
        AuthVerifierDB.Upsert(userId, verifier);
    }

    public void DeleteLoginVerifier(ulong userId)
    {
        AuthVerifierDB.ForceDelete(userId);
    }


    public void SetLoginMessageId(ulong userId, ulong messageId)
    {
        LoginMessageDB.Upsert(userId, messageId);
    }

    public ulong? GetLoginMessageId(ulong userId)
    {
        if (LoginMessageDB.TryGet(userId, out ulong messageId))
        {
            return messageId;
        }

        return null;        
    }

    public void DeleteLoginMessageId(ulong userId)
    {
        LoginMessageDB.ForceDelete(userId);
    }


    public bool HasUserInfo(ulong userId) => UserInfoDB.ContainsKey(userId);

    public void SetUserInfo(ulong userId, UserInfo userInfo)
    {
        UserInfoDB.Upsert(userId, userInfo);
    }

    public UserInfo GetUserInfo(ulong userId)
    {
        if (!UserInfoDB.TryGet(userId, out var userInfo))
        {
            throw new AccountExceptions.SessionTokenMissing();
        }

        if (userInfo.AesKey is not { Length: 32 })
        {
            throw new AccountExceptions.AesKeyMissing();
        }

        return userInfo;
    }

    public void DeleteUserInfo(ulong userId)
    {
        UserInfoDB.ForceDelete(userId);
    }


    public void Dispose()
    {
        LoginMessageDB.Dispose();
        AuthVerifierDB.Dispose();
        UserInfoDB.Dispose();
    }

    private sealed class UserInfoSerializer : ISerializer<UserInfo>
    {
        public Memory<byte> Serialize(in UserInfo entry) => MessagePackSerializer.Serialize(entry);

        public UserInfo Deserialize(Memory<byte> bytes) => MessagePackSerializer.Deserialize<UserInfo>(bytes.Span)!;
    }
}
