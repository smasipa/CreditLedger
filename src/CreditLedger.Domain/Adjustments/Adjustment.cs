using CreditLedger.Domain.Common;
using CreditLedger.Domain.Customers;

namespace CreditLedger.Domain.Adjustments;

public sealed class Adjustment
{
    public static readonly TimeSpan AllowedClockSkew = TimeSpan.FromMinutes(5);

    private Adjustment()
    {
    }

    private Adjustment(
        ExternalAdjustmentId externalAdjustmentId,
        CustomerId customerId,
        Money amount,
        AdjustmentReason reason,
        AdjustmentNotes notes,
        DateTimeOffset occurredAt,
        DateTimeOffset recordedAt)
    {
        Id = Guid.CreateVersion7(recordedAt);
        ExternalAdjustmentId = externalAdjustmentId;
        CustomerId = customerId;
        Amount = amount;
        Reason = reason.Value;
        Notes = notes.Value;
        OccurredAt = occurredAt.ToUniversalTime();
        RecordedAt = recordedAt.ToUniversalTime();
    }

    public Guid Id { get; private set; }

    public ExternalAdjustmentId ExternalAdjustmentId { get; private set; }

    public CustomerId CustomerId { get; private set; }

    public Money Amount { get; private set; }

    public string Reason { get; private set; } = string.Empty;

    public string? Notes { get; private set; }

    public DateTimeOffset OccurredAt { get; private set; }

    public DateTimeOffset RecordedAt { get; private set; }

    public bool HasSameFinancialEffectAs(CustomerId customerId, Money amount) =>
        CustomerId == customerId && Amount == amount;

    public static Result<Adjustment> Record(
        ExternalAdjustmentId externalAdjustmentId,
        CustomerId customerId,
        Money amount,
        AdjustmentReason reason,
        AdjustmentNotes notes,
        DateTimeOffset occurredAt,
        DateTimeOffset recordedAt)
    {
        List<Error> errors = [];

        if (amount.IsZero)
        {
            errors.Add(AdjustmentErrors.AmountIsZero);
        }

        if (occurredAt > recordedAt + AllowedClockSkew)
        {
            errors.Add(AdjustmentErrors.OccurredInTheFuture);
        }

        if (errors.Count > 0)
        {
            return Result<Adjustment>.Failure(errors);
        }

        return new Adjustment(externalAdjustmentId, customerId, amount, reason, notes, occurredAt, recordedAt);
    }
}
