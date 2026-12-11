using CreditLedger.Domain.Common;

namespace CreditLedger.Application.Adjustments.GetRecentAdjustments;

public static class GetRecentAdjustmentsErrors
{
    public static readonly Error LimitOutOfRange = Error.Validation(
        "adjustment.limit_out_of_range",
        $"The limit must be between {GetRecentAdjustmentsQuery.MinLimit} and {GetRecentAdjustmentsQuery.MaxLimit}.",
        nameof(GetRecentAdjustmentsQuery.Limit));
}
