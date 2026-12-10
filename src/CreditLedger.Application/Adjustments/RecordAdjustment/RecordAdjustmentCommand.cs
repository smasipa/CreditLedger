namespace CreditLedger.Application.Adjustments.RecordAdjustment;

public sealed record RecordAdjustmentCommand
{
    public string? ExternalAdjustmentId { get; init; }

    public string? CustomerId { get; init; }

    public decimal? Amount { get; init; }

    public string? Reason { get; init; }

    public DateTimeOffset? OccurredAt { get; init; }

    public string? Notes { get; init; }
}
