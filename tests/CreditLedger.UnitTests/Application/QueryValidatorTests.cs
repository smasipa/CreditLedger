using CreditLedger.Application.Adjustments.GetAdjustment;
using CreditLedger.Application.Balances.GetBalance;
using CreditLedger.Domain.Adjustments;
using CreditLedger.Domain.Customers;
using Shouldly;

namespace CreditLedger.UnitTests.Application;

public sealed class QueryValidatorTests
{
    [Fact]
    public void GetBalanceValidator_WithBlankCustomerId_ReportsRequiredOnTheField()
    {
        var error = new GetBalanceValidator().Validate(new GetBalanceQuery(" ")).ShouldHaveSingleItem();

        error.Code.ShouldBe(CustomerIdErrors.Required.Code);
        error.Field.ShouldBe(nameof(GetBalanceQuery.CustomerId));
    }

    [Fact]
    public void GetBalanceValidator_WithCustomerId_ReportsNothing()
    {
        new GetBalanceValidator().Validate(new GetBalanceQuery("C00123")).ShouldBeEmpty();
    }

    [Fact]
    public void GetAdjustmentValidator_WithTooLongExternalId_ReportsTooLongOnTheField()
    {
        var query = new GetAdjustmentQuery(new string('x', ExternalAdjustmentId.MaxLength + 1));

        var error = new GetAdjustmentValidator().Validate(query).ShouldHaveSingleItem();

        error.Code.ShouldBe(ExternalAdjustmentIdErrors.TooLong.Code);
        error.Field.ShouldBe(nameof(GetAdjustmentQuery.ExternalAdjustmentId));
    }
}
