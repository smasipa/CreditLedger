using CreditLedger.Domain.Adjustments;
using CreditLedger.Domain.Customers;
using CreditLedger.UnitTests.Builders;
using Shouldly;

namespace CreditLedger.UnitTests.Domain;

public sealed class CustomerBalanceTests
{
    private static readonly CustomerId Customer = CustomerId.Create(AdjustmentBuilder.DefaultCustomerId).Value;
    private static readonly DateTimeOffset AsOf = AdjustmentBuilder.DefaultRecordedAt;

    [Fact]
    public void Calculate_WithEmptyHistory_ReturnsZero()
    {
        var balance = CustomerBalance.Calculate(Customer, [], AsOf);

        balance.Balance.Value.ShouldBe(0m);
    }

    [Fact]
    public void Calculate_WithMixOfCreditsAndDebits_ReturnsNetAmount()
    {
        Adjustment[] history =
        [
            new AdjustmentBuilder().WithAmount(50.00m).Build(),
            new AdjustmentBuilder().WithAmount(-20.25m).Build(),
            new AdjustmentBuilder().WithAmount(245.75m).Build(),
        ];

        var balance = CustomerBalance.Calculate(Customer, history, AsOf);

        balance.Balance.Value.ShouldBe(275.50m);
    }

    [Fact]
    public void Calculate_WithOutOfOrderOccurredAt_ReturnsSameBalanceAsChronologicalOrder()
    {
        var earliest = new AdjustmentBuilder().WithAmount(100.00m).OccurredAt(AsOf.AddDays(-3)).Build();
        var middle = new AdjustmentBuilder().WithAmount(-40.10m).OccurredAt(AsOf.AddDays(-2)).Build();
        var latest = new AdjustmentBuilder().WithAmount(15.05m).OccurredAt(AsOf.AddDays(-1)).Build();

        var chronological = CustomerBalance.Calculate(Customer, [earliest, middle, latest], AsOf);
        var outOfOrder = CustomerBalance.Calculate(Customer, [latest, earliest, middle], AsOf);

        outOfOrder.Balance.ShouldBe(chronological.Balance);
        outOfOrder.Balance.Value.ShouldBe(74.95m);
    }

    [Fact]
    public void Calculate_WhenDebitsExceedCredits_ReturnsNegativeBalance()
    {
        Adjustment[] history =
        [
            new AdjustmentBuilder().WithAmount(10.00m).Build(),
            new AdjustmentBuilder().WithAmount(-35.50m).Build(),
        ];

        var balance = CustomerBalance.Calculate(Customer, history, AsOf);

        balance.Balance.Value.ShouldBe(-25.50m);
    }

    [Fact]
    public void Calculate_ExcludesAdjustmentsThatOccurAfterAsOf()
    {
        Adjustment[] history =
        [
            new AdjustmentBuilder().WithAmount(10.00m).OccurredAt(AsOf.AddMinutes(-1)).Build(),
            new AdjustmentBuilder().WithAmount(99.00m).OccurredAt(AsOf.AddMinutes(1)).RecordedAt(AsOf).Build(),
        ];

        var balance = CustomerBalance.Calculate(Customer, history, AsOf);

        balance.Balance.Value.ShouldBe(10.00m);
    }

    [Fact]
    public void Calculate_IgnoresOtherCustomersAdjustments()
    {
        Adjustment[] history =
        [
            new AdjustmentBuilder().WithAmount(10.00m).Build(),
            new AdjustmentBuilder().ForCustomer("C00999").WithAmount(500.00m).Build(),
        ];

        var balance = CustomerBalance.Calculate(Customer, history, AsOf);

        balance.Balance.Value.ShouldBe(10.00m);
    }

    [Fact]
    public void Calculate_ReturnsAsOfInUtc()
    {
        var asOfInJohannesburg = new DateTimeOffset(2026, 11, 12, 12, 30, 5, TimeSpan.FromHours(2));

        var balance = CustomerBalance.Calculate(Customer, [], asOfInJohannesburg);

        balance.AsOf.Offset.ShouldBe(TimeSpan.Zero);
        balance.AsOf.ShouldBe(asOfInJohannesburg);
    }

    [Fact]
    public void Calculate_WithCustomerIdInDifferentCase_IncludesTheirAdjustments()
    {
        Adjustment[] history = [new AdjustmentBuilder().WithAmount(50.00m).Build()];
        var sameCustomerInLowerCase = CustomerId.Create(AdjustmentBuilder.DefaultCustomerId.ToLowerInvariant()).Value;

        var balance = CustomerBalance.Calculate(sameCustomerInLowerCase, history, AsOf);

        balance.Balance.Value.ShouldBe(50.00m);
    }
}
