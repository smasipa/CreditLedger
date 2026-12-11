using CreditLedger.Application.Abstractions.Validation;
using CreditLedger.Domain.Common;
using CreditLedger.Domain.Customers;

namespace CreditLedger.Application.Adjustments.GetRecentAdjustments;

internal sealed class GetRecentAdjustmentsValidator : IValidator<GetRecentAdjustmentsQuery>
{
    public IReadOnlyList<Error> Validate(GetRecentAdjustmentsQuery query) =>
    [
        .. CustomerId.Create(query.CustomerId).ErrorsWithField(nameof(query.CustomerId)),
        .. LimitErrors(query.Limit),
    ];

    private static IEnumerable<Error> LimitErrors(int? limit) =>
        limit.HasValue && (limit.Value < GetRecentAdjustmentsQuery.MinLimit || limit.Value > GetRecentAdjustmentsQuery.MaxLimit)
            ? [GetRecentAdjustmentsErrors.LimitOutOfRange]
            : [];
}
