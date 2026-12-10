using CreditLedger.Domain.Adjustments;
using Shouldly;

namespace CreditLedger.UnitTests.Domain;

public sealed class AdjustmentTextTests
{
    [Fact]
    public void AdjustmentReason_Create_TrimsWhitespace()
    {
        AdjustmentReason.Create("  Return ").Value.Value.ShouldBe("Return");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AdjustmentReason_Create_WhenMissing_FailsAsRequired(string? value)
    {
        AdjustmentReason.Create(value).Errors.ShouldHaveSingleItem().ShouldBe(AdjustmentReasonErrors.Required);
    }

    [Fact]
    public void AdjustmentReason_Create_LongerThanMaximum_Fails()
    {
        var tooLong = new string('r', AdjustmentReason.MaxLength + 1);

        AdjustmentReason.Create(tooLong).Errors.ShouldHaveSingleItem().ShouldBe(AdjustmentReasonErrors.TooLong);
    }

    [Fact]
    public void AdjustmentReason_Create_AtMaximumLength_Succeeds()
    {
        AdjustmentReason.Create(new string('r', AdjustmentReason.MaxLength)).IsSuccess.ShouldBeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AdjustmentNotes_Create_WhenBlank_IsNone(string? value)
    {
        var notes = AdjustmentNotes.Create(value).Value;

        notes.ShouldBe(AdjustmentNotes.None);
        notes.Value.ShouldBeNull();
    }

    [Fact]
    public void AdjustmentNotes_Create_TrimsWhitespace()
    {
        AdjustmentNotes.Create(" RMA-441  ").Value.Value.ShouldBe("RMA-441");
    }

    [Fact]
    public void AdjustmentNotes_Create_LongerThanMaximum_Fails()
    {
        var tooLong = new string('n', AdjustmentNotes.MaxLength + 1);

        AdjustmentNotes.Create(tooLong).Errors.ShouldHaveSingleItem().ShouldBe(AdjustmentNotesErrors.TooLong);
    }
}
