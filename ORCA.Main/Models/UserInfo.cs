using MessagePack;

namespace ORCA.Main.Models;

[MessagePackObject]
public sealed record UserInfo
{
    [Key(0)]
    public required ulong TokenMessageId { get; init; }

    [Key(1)]
    public required byte[] AesKey { get; init; }

    [Key(2)]
    public ulong BulletTokenExpTime { get; set; }

    [Key(3)]
    public ulong NintendoId { get; set; }

    [Key(4)]
    public string NsaId { get; set; } = string.Empty;

    [Key(5)]
    public string Country { get; set; } = string.Empty;

    [Key(6)]
    public string Language { get; set; } = string.Empty;
}
