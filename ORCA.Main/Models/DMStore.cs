using MessagePack;

namespace ORCA.Main.Models;

[MessagePackObject]
public sealed record DMStore
{
    [Key(0)]
    [MessagePackFormatter(typeof(JwtTokenFormatter<,>))]
    public string? SessionToken { get; set; }

    [Key(1)]
    [MessagePackFormatter(typeof(JwtTokenFormatter<,>))]
    public string? IdToken { get; set; }

    [Key(2)]
    [MessagePackFormatter(typeof(JwtTokenFormatter<,>))]
    public string? AccessToken { get; set; }

    [Key(3)]
    [MessagePackFormatter(typeof(JwtTokenFormatter<,>))]
    public string? NsaToken { get; set; }

    [Key(4)]
    public string? BulletToken { get; set; }

    // Keep token values out of the record's generated text representation.
    public override string ToString() => nameof(DMStore);
}
