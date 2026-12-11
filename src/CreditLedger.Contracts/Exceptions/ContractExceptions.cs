using System.Text.Json;

namespace CreditLedger.Contracts.Exceptions;

internal static class ContractExceptions
{
    public static JsonException TimestampWithoutTimeZone() =>
        new("Timestamps must be ISO 8601 with a time zone, for example 2026-11-12T10:30:00Z.");
}
