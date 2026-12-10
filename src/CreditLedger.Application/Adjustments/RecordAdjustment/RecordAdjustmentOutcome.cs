using CreditLedger.Domain.Adjustments;

namespace CreditLedger.Application.Adjustments.RecordAdjustment;

public sealed class RecordAdjustmentOutcome
{
    private RecordAdjustmentOutcome(Adjustment adjustment, bool isNewlyRecorded)
    {
        Adjustment = adjustment;
        IsNewlyRecorded = isNewlyRecorded;
    }

    public Adjustment Adjustment { get; }

    public bool IsNewlyRecorded { get; }

    public static RecordAdjustmentOutcome Recorded(Adjustment adjustment) => new(adjustment, isNewlyRecorded: true);

    public static RecordAdjustmentOutcome AlreadyRecorded(Adjustment adjustment) => new(adjustment, isNewlyRecorded: false);
}
