using CreditLedger.Domain.Adjustments;
using CreditLedger.Domain.Common;
using CreditLedger.Domain.Customers;

namespace CreditLedger.UnitTests.Builders;

internal sealed class AdjustmentBuilder
{
    public static readonly DateTimeOffset DefaultOccurredAt = new(2026, 11, 12, 10, 30, 0, TimeSpan.Zero);
    public static readonly DateTimeOffset DefaultRecordedAt = new(2026, 11, 12, 10, 30, 5, TimeSpan.Zero);
    public const string DefaultCustomerId = "C00123";

    private string _externalAdjustmentId = "adj-2026-0001";
    private string _customerId = DefaultCustomerId;
    private decimal _amount = 50.00m;
    private string _reason = "Return";
    private string? _notes = "RMA-441";
    private DateTimeOffset _occurredAt = DefaultOccurredAt;
    private DateTimeOffset _recordedAt = DefaultRecordedAt;

    public AdjustmentBuilder WithExternalAdjustmentId(string externalAdjustmentId)
    {
        _externalAdjustmentId = externalAdjustmentId;
        return this;
    }

    public AdjustmentBuilder ForCustomer(string customerId)
    {
        _customerId = customerId;
        return this;
    }

    public AdjustmentBuilder WithAmount(decimal amount)
    {
        _amount = amount;
        return this;
    }

    public AdjustmentBuilder WithReason(string reason)
    {
        _reason = reason;
        return this;
    }

    public AdjustmentBuilder WithNotes(string? notes)
    {
        _notes = notes;
        return this;
    }

    public AdjustmentBuilder OccurredAt(DateTimeOffset occurredAt)
    {
        _occurredAt = occurredAt;
        return this;
    }

    public AdjustmentBuilder RecordedAt(DateTimeOffset recordedAt)
    {
        _recordedAt = recordedAt;
        return this;
    }

    public Result<Adjustment> TryBuild() => Adjustment.Record(
        ExternalAdjustmentId.Create(_externalAdjustmentId).Value,
        CustomerId.Create(_customerId).Value,
        Money.Create(_amount).Value,
        AdjustmentReason.Create(_reason).Value,
        AdjustmentNotes.Create(_notes).Value,
        occurredAt: _occurredAt,
        recordedAt: _recordedAt);

    public Adjustment Build() => TryBuild().Value;
}
