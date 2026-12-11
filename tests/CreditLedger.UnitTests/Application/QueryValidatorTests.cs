using CreditLedger.Application.Adjustments.GetAdjustment;
using CreditLedger.Application.Adjustments.GetRecentAdjustments;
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

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(GetRecentAdjustmentsQuery.MaxLimit + 1)]
    public void GetRecentAdjustmentsValidator_WithLimitOutOfRange_ReportsLimitOutOfRange(int limit)
    {
        var error = new GetRecentAdjustmentsValidator().Validate(new GetRecentAdjustmentsQuery("C00123", limit)).ShouldHaveSingleItem();

        error.Code.ShouldBe(GetRecentAdjustmentsErrors.LimitOutOfRange.Code);
        error.Field.ShouldBe(nameof(GetRecentAdjustmentsQuery.Limit));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(GetRecentAdjustmentsQuery.MinLimit)]
    [InlineData(GetRecentAdjustmentsQuery.MaxLimit)]
    public void GetRecentAdjustmentsValidator_WithMissingOrInRangeLimit_ReportsNothing(int? limit)
    {
        new GetRecentAdjustmentsValidator().Validate(new GetRecentAdjustmentsQuery("C00123", limit)).ShouldBeEmpty();
    }

    [Fact]
    public void GetRecentAdjustmentsValidator_WithBlankCustomerAndBadLimit_ReportsBoth()
    {
        var errors = new GetRecentAdjustmentsValidator().Validate(new GetRecentAdjustmentsQuery(" ", 0));

        errors.Select(error => error.Field).ShouldBe(
            [nameof(GetRecentAdjustmentsQuery.CustomerId), nameof(GetRecentAdjustmentsQuery.Limit)]);
    }
}
