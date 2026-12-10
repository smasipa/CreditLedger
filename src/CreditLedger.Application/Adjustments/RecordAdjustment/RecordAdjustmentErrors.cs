using CreditLedger.Domain.Common;

namespace CreditLedger.Application.Adjustments.RecordAdjustment;

public static class RecordAdjustmentErrors
{
    public static readonly Error AmountRequired = Error.Validation(
        "adjustment.amount_required",
        "An amount is required.",
        nameof(RecordAdjustmentCommand.Amount));

    public static readonly Error OccurredAtRequired = Error.Validation(
        "adjustment.occurred_at_required",
        "The time the adjustment occurred is required.",
        nameof(RecordAdjustmentCommand.OccurredAt));
}
