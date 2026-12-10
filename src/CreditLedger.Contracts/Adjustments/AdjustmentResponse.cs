using System.Text.Json.Serialization;
using CreditLedger.Contracts.Json;

namespace CreditLedger.Contracts.Adjustments;

public sealed class AdjustmentResponse(
    string externalAdjustmentId,
    string customerId,
    decimal amount,
    string reason,
    string? notes,
    DateTimeOffset occurredAt,
    DateTimeOffset recordedAt)
{
    public string ExternalAdjustmentId { get; } = externalAdjustmentId;

    public string CustomerId { get; } = customerId;

    [JsonConverter(typeof(MoneyJsonConverter))]
    public decimal Amount { get; } = amount;

    public string Reason { get; } = reason;

    public string? Notes { get; } = notes;

    [JsonConverter(typeof(UtcTimestampJsonConverter))]
    public DateTimeOffset OccurredAt { get; } = occurredAt;

    [JsonConverter(typeof(UtcTimestampJsonConverter))]
    public DateTimeOffset RecordedAt { get; } = recordedAt;
}
