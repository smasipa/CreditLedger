using CreditLedger.Application.Abstractions;
using CreditLedger.Application.Abstractions.Messaging;
using CreditLedger.Domain.Adjustments;
using CreditLedger.Domain.Common;
using CreditLedger.Domain.Customers;

namespace CreditLedger.Application.Adjustments.GetRecentAdjustments;

internal sealed class GetRecentAdjustmentsHandler(IAdjustmentRepository adjustments)
    : IRequestHandler<GetRecentAdjustmentsQuery, IReadOnlyList<Adjustment>>
{
    public async Task<Result<IReadOnlyList<Adjustment>>> HandleAsync(
        GetRecentAdjustmentsQuery query,
        CancellationToken cancellationToken)
    {
        var customerId = CustomerId.Create(query.CustomerId).Value;
        var limit = query.Limit ?? GetRecentAdjustmentsQuery.DefaultLimit;

        var recent = await adjustments.ListRecentByCustomerAsync(customerId, limit, cancellationToken);

        return Result<IReadOnlyList<Adjustment>>.Success(recent);
    }
}
