using System.Text.Json.Serialization;
using CreditLedger.Contracts.Json;

namespace CreditLedger.Contracts.Adjustments;

public sealed record RecordAdjustmentRequest
{
    public string? ExternalAdjustmentId { get; init; }

    public string? CustomerId { get; init; }

    public decimal? Amount { get; init; }

    public string? Reason { get; init; }

    [JsonConverter(typeof(UtcTimestampJsonConverter))]
    public DateTimeOffset? OccurredAt { get; init; }

    public string? Notes { get; init; }
}
