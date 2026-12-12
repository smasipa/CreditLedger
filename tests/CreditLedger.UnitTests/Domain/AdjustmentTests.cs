using CreditLedger.Domain.Adjustments;
using CreditLedger.Domain.Common;
using CreditLedger.UnitTests.Builders;
using Shouldly;

namespace CreditLedger.UnitTests.Domain;

public sealed class AdjustmentTests
{
    [Fact]
    public void Record_WithValidInput_StoresTimesInUtc()
    {
        var occurredInJohannesburg = new DateTimeOffset(2026, 11, 12, 12, 30, 0, TimeSpan.FromHours(2));

        var adjustment = new AdjustmentBuilder().OccurredAt(occurredInJohannesburg).Build();

        adjustment.OccurredAt.Offset.ShouldBe(TimeSpan.Zero);
        adjustment.OccurredAt.ShouldBe(occurredInJohannesburg);
        adjustment.RecordedAt.Offset.ShouldBe(TimeSpan.Zero);
    }

    [Fact]
    public void Record_WithZeroAmount_Fails()
    {
        var result = new AdjustmentBuilder().WithAmount(0m).TryBuild();

        result.Errors.ShouldHaveSingleItem().ShouldBe(AdjustmentErrors.AmountIsZero);
    }

    [Fact]
    public void Record_OccurringWithinAllowedClockSkew_Succeeds()
    {
        var recordedAt = AdjustmentBuilder.DefaultRecordedAt;

        var result = new AdjustmentBuilder()
            .RecordedAt(recordedAt)
            .OccurredAt(recordedAt + Adjustment.AllowedClockSkew)
            .TryBuild();

        result.IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public void Record_OccurringBeyondAllowedClockSkew_BreaksBusinessRule()
    {
        var recordedAt = AdjustmentBuilder.DefaultRecordedAt;

        var result = new AdjustmentBuilder()
            .RecordedAt(recordedAt)
            .OccurredAt(recordedAt + Adjustment.AllowedClockSkew + TimeSpan.FromSeconds(1))
            .TryBuild();

        var error = result.Errors.ShouldHaveSingleItem();
        error.ShouldBe(AdjustmentErrors.OccurredInTheFuture);
        error.Kind.ShouldBe(ErrorKind.BusinessRule);
    }

    [Fact]
    public void Record_WithSeveralProblems_ReportsEveryError()
    {
        var recordedAt = AdjustmentBuilder.DefaultRecordedAt;

        var result = new AdjustmentBuilder()
            .WithAmount(0m)
            .RecordedAt(recordedAt)
            .OccurredAt(recordedAt.AddDays(1))
            .TryBuild();

        result.Errors.ShouldBe([AdjustmentErrors.AmountIsZero, AdjustmentErrors.OccurredInTheFuture], ignoreOrder: true);
    }

    [Fact]
    public void HasSameFinancialEffectAs_WithSameCustomerAndAmount_IgnoresReasonAndTiming()
    {
        var original = new AdjustmentBuilder().WithAmount(120.00m).Build();

        original.HasSameFinancialEffectAs(original.CustomerId, Money.Create(120m).Value).ShouldBeTrue();
    }

    [Fact]
    public void HasSameFinancialEffectAs_WithDifferentAmount_IsFalse()
    {
        var original = new AdjustmentBuilder().WithAmount(120.00m).Build();

        original.HasSameFinancialEffectAs(original.CustomerId, Money.Create(-120.00m).Value).ShouldBeFalse();
    }

    [Fact]
    public void HasSameFinancialEffectAs_WithDifferentCustomer_IsFalse()
    {
        var original = new AdjustmentBuilder().Build();
        var otherCustomer = new AdjustmentBuilder().ForCustomer("C00999").Build().CustomerId;

        original.HasSameFinancialEffectAs(otherCustomer, original.Amount).ShouldBeFalse();
    }

    [Fact]
    public void HasSameFinancialEffectAs_WithCustomerIdInDifferentCase_IsTrue()
    {
        var original = new AdjustmentBuilder().Build();
        var sameCustomerInLowerCase = new AdjustmentBuilder().ForCustomer(AdjustmentBuilder.DefaultCustomerId.ToLowerInvariant()).Build().CustomerId;

        original.HasSameFinancialEffectAs(sameCustomerInLowerCase, original.Amount).ShouldBeTrue();
    }
}
