using CreditLedger.Domain.Adjustments;
using CreditLedger.Domain.Customers;
using Shouldly;

namespace CreditLedger.UnitTests.Domain;

public sealed class IdentifierTests
{
    [Fact]
    public void CustomerId_Create_TrimsWhitespace()
    {
        CustomerId.Create("  C00123 ").Value.Value.ShouldBe("C00123");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CustomerId_Create_WhenMissing_FailsAsRequired(string? value)
    {
        CustomerId.Create(value).Errors.ShouldHaveSingleItem().ShouldBe(CustomerIdErrors.Required);
    }

    [Fact]
    public void CustomerId_Create_LongerThanMaximum_Fails()
    {
        var tooLong = new string('C', CustomerId.MaxLength + 1);

        CustomerId.Create(tooLong).Errors.ShouldHaveSingleItem().ShouldBe(CustomerIdErrors.TooLong);
    }

    [Fact]
    public void CustomerId_Create_AtMaximumLength_Succeeds()
    {
        CustomerId.Create(new string('C', CustomerId.MaxLength)).IsSuccess.ShouldBeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ExternalAdjustmentId_Create_WhenMissing_FailsAsRequired(string? value)
    {
        ExternalAdjustmentId.Create(value).Errors.ShouldHaveSingleItem().ShouldBe(ExternalAdjustmentIdErrors.Required);
    }

    [Fact]
    public void ExternalAdjustmentId_Create_LongerThanMaximum_Fails()
    {
        var tooLong = new string('a', ExternalAdjustmentId.MaxLength + 1);

        ExternalAdjustmentId.Create(tooLong).Errors.ShouldHaveSingleItem().ShouldBe(ExternalAdjustmentIdErrors.TooLong);
    }

    [Fact]
    public void ExternalAdjustmentId_WithSameValue_AreEqual()
    {
        ExternalAdjustmentId.Create("adj-2026-0042").Value
            .ShouldBe(ExternalAdjustmentId.Create(" adj-2026-0042 ").Value);
    }

    [Fact]
    public void CustomerId_DifferingOnlyInCase_AreEqualWithSameHashCode()
    {
        var upper = CustomerId.Create("C00123-AB").Value;
        var lower = CustomerId.Create("c00123-ab").Value;

        upper.ShouldBe(lower);
        upper.GetHashCode().ShouldBe(lower.GetHashCode());
    }

    [Fact]
    public void ExternalAdjustmentId_DifferingOnlyInCase_AreEqualWithSameHashCode()
    {
        var upper = ExternalAdjustmentId.Create("ADJ-2026-0042").Value;
        var lower = ExternalAdjustmentId.Create("adj-2026-0042").Value;

        upper.ShouldBe(lower);
        upper.GetHashCode().ShouldBe(lower.GetHashCode());
    }
}
