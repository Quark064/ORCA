using System.Text.Json;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

// Some enums in the published schema are incomplete. A new value should not discard the entire response.
internal sealed class SplatnetEnumConverter<TEnum> : JsonConverter<TEnum> where TEnum : struct, Enum
{
    private static readonly JsonConverter<TEnum> Converter = (JsonConverter<TEnum>)
        new JsonStringEnumConverter<TEnum>(JsonNamingPolicy.SnakeCaseUpper, allowIntegerValues: false)
            .CreateConverter(typeof(TEnum), JsonSerializerOptions.Default);

    public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        try
        {
            return Converter.Read(ref reader, typeToConvert, options);
        }
        catch (JsonException) when (reader.TokenType == JsonTokenType.String)
        {
            return default;
        }
    }

    public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options) =>
        Converter.Write(writer, value, options);
}
