using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CreditLedger.Contracts.Json;

public sealed class MoneyJsonConverter : JsonConverter<decimal>
{
    private const string TwoDecimalPlaces = "0.00";

    public override decimal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.GetDecimal();

    public override void Write(Utf8JsonWriter writer, decimal value, JsonSerializerOptions options) =>
        writer.WriteRawValue(value.ToString(TwoDecimalPlaces, CultureInfo.InvariantCulture));
}
