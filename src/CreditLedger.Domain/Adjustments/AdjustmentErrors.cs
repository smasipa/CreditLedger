using CreditLedger.Domain.Common;

namespace CreditLedger.Domain.Adjustments;

public static class AdjustmentErrors
{
    public static readonly Error AmountIsZero = Error.Validation(
        "adjustment.amount_zero",
        "An adjustment amount cannot be zero.",
        nameof(Adjustment.Amount));

    public static readonly Error OccurredInTheFuture = Error.BusinessRule(
        "adjustment.occurred_in_the_future",
        $"An adjustment cannot occur more than {Adjustment.AllowedClockSkew.TotalMinutes} minutes in the future.",
        nameof(Adjustment.OccurredAt));

    public static readonly Error ExternalIdUsedForDifferentAdjustment = Error.Conflict(
        "adjustment.external_id_conflict",
        "This external adjustment id is already recorded for a different customer or amount.",
        nameof(Adjustment.ExternalAdjustmentId));

    public static readonly Error NotFound = Error.NotFound(
        "adjustment.not_found",
        "No adjustment has this external adjustment id.");
}
