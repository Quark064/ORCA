using MessagePack;
using SerializerFoundation;
using System.Buffers.Text;

namespace ORCA.Main.Models;

[MessagePackObject]
public sealed class JwtTokenStore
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
            Header = Base64Url.DecodeFromChars(parts[0]),
            Body = Base64Url.DecodeFromChars(parts[1]),
            Signature = Base64Url.DecodeFromChars(parts[2]),
        };
    }

    public string GetToken()
    {
        var header = Base64Url.EncodeToString(Header);
        var body = Base64Url.EncodeToString(Body);
        var signature = Base64Url.EncodeToString(Signature);

        return $"{header}.{body}.{signature}";
    }
}

public sealed partial class JwtTokenFormatter<TWriteBuffer, TReadBuffer>
    : IMessagePackFormatter<TWriteBuffer, TReadBuffer, string?>
    where TWriteBuffer : struct, IWriteBuffer, allows ref struct
    where TReadBuffer : struct, IReadBuffer, allows ref struct
{
    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, JwtTokenStore?>? _formatter;

    private IMessagePackFormatter<TWriteBuffer, TReadBuffer, JwtTokenStore?> Formatter =>
        _formatter ?? throw new InvalidOperationException("Formatter has not been initialized.");

    public void Initialize(MessagePackFormatterResolver resolver)
    {
        _formatter = resolver.GetFormatter<TWriteBuffer, TReadBuffer, JwtTokenStore?>();
    }

    public void Serialize(ref TWriteBuffer buffer, ref SerializeState state, string? value)
    {
        JwtTokenStore? token = null;
        if (value != null)
        {
            token = JwtTokenStore.FromToken(value);
        }

        state.Enter();
        try
        {
            Formatter.Serialize(ref buffer, ref state, token);
        }
        finally
        {
            state.Exit();
        }
    }

    public void Deserialize(ref TReadBuffer buffer, ref DeserializeState state, ref string? value)
    {
        JwtTokenStore? token = null;

        state.Enter();
        try
        {
            Formatter.Deserialize(ref buffer, ref state, ref token);
        }
        finally
        {
            state.Exit();
        }

        value = token?.GetToken();
    }
}
