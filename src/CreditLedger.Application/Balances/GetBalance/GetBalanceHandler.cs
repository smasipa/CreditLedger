using CreditLedger.Application.Abstractions;
using CreditLedger.Application.Abstractions.Messaging;
using CreditLedger.Domain.Common;
using CreditLedger.Domain.Customers;

namespace CreditLedger.Application.Balances.GetBalance;

internal sealed class GetBalanceHandler(IAdjustmentRepository adjustments, TimeProvider timeProvider)
    : IRequestHandler<GetBalanceQuery, CustomerBalance>
{
    public async Task<Result<CustomerBalance>> HandleAsync(GetBalanceQuery query, CancellationToken cancellationToken)
    {
        var customerId = CustomerId.Create(query.CustomerId).Value;
        var asOf = timeProvider.GetUtcNow();

        var history = await adjustments.ListByCustomerAsync(customerId, cancellationToken);

        return CustomerBalance.Calculate(customerId, history, asOf);
    }
}
