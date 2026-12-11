using CreditLedger.Domain.Adjustments;
using CreditLedger.Domain.Common;

namespace CreditLedger.Domain.Customers;

public sealed class CustomerBalance
{
    private CustomerBalance(CustomerId customerId, Money balance, DateTimeOffset asOf)
    {
        CustomerId = customerId;
        Balance = balance;
        AsOf = asOf;
    }

    public CustomerId CustomerId { get; }

    public Money Balance { get; }

    public DateTimeOffset AsOf { get; }

    public static CustomerBalance Calculate(
        CustomerId customerId,
        IEnumerable<Adjustment> history,
        DateTimeOffset asOf)
    {
        var balance = history
            .Where(adjustment => adjustment.CustomerId == customerId && adjustment.OccurredAt <= asOf)
            .Aggregate(Money.Zero, (total, adjustment) => total + adjustment.Amount);

        return new CustomerBalance(customerId, balance, asOf.ToUniversalTime());
    }
}
