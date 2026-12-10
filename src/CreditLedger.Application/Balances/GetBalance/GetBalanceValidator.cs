using CreditLedger.Application.Abstractions.Validation;
using CreditLedger.Domain.Common;
using CreditLedger.Domain.Customers;

namespace CreditLedger.Application.Balances.GetBalance;

internal sealed class GetBalanceValidator : IValidator<GetBalanceQuery>
{
    public IReadOnlyList<Error> Validate(GetBalanceQuery query) =>
        CustomerId.Create(query.CustomerId).ErrorsWithField(nameof(query.CustomerId)).ToArray();
}
