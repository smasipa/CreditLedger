using System.Globalization;
using CreditLedger.Domain.Common;
using Shouldly;

namespace CreditLedger.UnitTests.Domain;

public sealed class MoneyTests
{
    [Theory]
    [InlineData("50")]
    [InlineData("50.1")]
    [InlineData("50.10")]
    [InlineData("-0.01")]
    [InlineData("99999999999999999.99")]
    public void Create_WithAtMostTwoDecimalPlaces_Succeeds(string amount)
    {
        var money = Money.Create(Parse(amount));

        money.IsSuccess.ShouldBeTrue();
        money.Value.Value.ShouldBe(Parse(amount));
    }

    [Theory]
    [InlineData("50.005")]
    [InlineData("0.001")]
    [InlineData("-10.999")]
    public void Create_WithMoreThanTwoDecimalPlaces_FailsInsteadOfRounding(string amount)
    {
        var money = Money.Create(Parse(amount));

        money.Errors.ShouldHaveSingleItem().ShouldBe(MoneyErrors.TooManyDecimalPlaces);
    }

    [Fact]
    public void Create_BeyondStorageRange_Fails()
    {
        var money = Money.Create(Money.MaxAbsoluteAmount + 1m);

        money.Errors.ShouldHaveSingleItem().ShouldBe(MoneyErrors.OutOfRange);
    }

    [Fact]
    public void Addition_KeepsEveryCent()
    {
        var total = Money.Create(0.10m).Value + Money.Create(0.20m).Value;

        total.Value.ShouldBe(0.30m);
    }

    private static decimal Parse(string amount) => decimal.Parse(amount, CultureInfo.InvariantCulture);
}
