using CreditLedger.Domain.Adjustments;

namespace CreditLedger.Application.Abstractions;

public sealed class StoredAdjustment
{
    private StoredAdjustment(Adjustment adjustment, bool wasAdded)
    {
        Adjustment = adjustment;
        WasAdded = wasAdded;
    }

    public Adjustment Adjustment { get; }

    public bool WasAdded { get; }

    public static StoredAdjustment Added(Adjustment adjustment) => new(adjustment, wasAdded: true);

    public static StoredAdjustment AlreadyStored(Adjustment adjustment) => new(adjustment, wasAdded: false);
}
