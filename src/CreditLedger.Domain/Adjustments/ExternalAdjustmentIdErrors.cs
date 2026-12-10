using CreditLedger.Domain.Common;

namespace CreditLedger.Domain.Adjustments;

public static class ExternalAdjustmentIdErrors
{
    public static readonly Error Required = Error.Validation(
        "external_adjustment_id.required",
        "An external adjustment id is required.");

    public static readonly Error TooLong = Error.Validation(
        "external_adjustment_id.too_long",
        $"An external adjustment id can be at most {ExternalAdjustmentId.MaxLength} characters.");
}
