using CreditLedger.Domain.Adjustments;
using CreditLedger.Domain.Common;
using CreditLedger.UnitTests.Builders;
using Shouldly;

namespace CreditLedger.UnitTests.Domain;

public sealed class AdjustmentTests
{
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
}
