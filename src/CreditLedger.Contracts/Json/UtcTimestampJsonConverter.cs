using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using CreditLedger.Contracts.Exceptions;

namespace CreditLedger.Contracts.Json;

public sealed class UtcTimestampJsonConverter : JsonConverter<DateTimeOffset>
{
    private const string UtcIso8601Format = "yyyy-MM-dd'T'HH:mm:ss.FFFFFFF'Z'";

    public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String || !TryParseWithTimeZone(reader.GetString(), out var timestamp))
        {
            throw ContractExceptions.TimestampWithoutTimeZone();
        }

        return timestamp.ToUniversalTime();
    }

    public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.UtcDateTime.ToString(UtcIso8601Format, CultureInfo.InvariantCulture));

    private static bool TryParseWithTimeZone(string? text, out DateTimeOffset timestamp)
    {
        var hasTimeZone = DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var parsed)
            && parsed.Kind != DateTimeKind.Unspecified;

        timestamp = default;
        return hasTimeZone
            && DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out timestamp);
    }
}
