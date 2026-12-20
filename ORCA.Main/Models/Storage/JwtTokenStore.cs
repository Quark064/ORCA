using System.Buffers.Text;
using MessagePack;

namespace ORCA.Main.Models.Storage;

[MessagePackObject]
public class JwtTokenStore
{
    [Key(0)]
    public required byte[] Header { get; init; }

    [Key(1)]
    public required byte[] Body { get; init; }

    [Key(2)]
    public required byte[] Signature { get; init; }

    public static JwtTokenStore FromToken(string token)
    {
        string[] parts = token.Split(".");
        if (parts.Length != 3)
        {
            throw new ArgumentException("The provided string is not a valid JWT!");
        }

        return new JwtTokenStore()
        {
            Body = Base64Url.DecodeFromChars(parts[0]),
            Header = Base64Url.DecodeFromChars(parts[1]),
            Signature = Base64Url.DecodeFromChars(parts[2]),
        };
    }

    public string GetToken()
    {
        var header = Base64Url.EncodeToChars(Header);
        var body = Base64Url.EncodeToChars(Body);
        var signature = Base64Url.EncodeToChars(Signature);

        return $"{header}.{body}.{signature}";
    }
}
