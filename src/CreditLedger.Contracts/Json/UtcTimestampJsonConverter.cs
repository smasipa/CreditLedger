using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CreditLedger.Contracts.Json;

public sealed class UtcTimestampJsonConverter : JsonConverter<DateTimeOffset>
{
    private const string UtcIso8601Format = "yyyy-MM-dd'T'HH:mm:ss.FFFFFFF'Z'";

    public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.GetDateTimeOffset();

    public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.UtcDateTime.ToString(UtcIso8601Format, CultureInfo.InvariantCulture));
}
