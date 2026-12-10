using CreditLedger.Domain.Common;

namespace CreditLedger.Domain.Adjustments;

public static class AdjustmentReasonErrors
{
    public static readonly Error Required = Error.Validation(
        "adjustment.reason_required",
        "A reason is required.");

    public static readonly Error TooLong = Error.Validation(
        "adjustment.reason_too_long",
        $"A reason can be at most {AdjustmentReason.MaxLength} characters.");
}
