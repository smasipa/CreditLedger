using System.Globalization;
using CreditLedger.Web.Formatting;
using Shouldly;

namespace CreditLedger.UnitTests.Web;

public sealed class LedgerFormatTests
{
    [Theory]
    [InlineData("1234.5", "1,234.50")]
    [InlineData("0", "0.00")]
    [InlineData("-20.5", "-20.50")]
    public void Money_ShowsTwoDecimalsWithThousandSeparators(string amount, string expected)
    {
        LedgerFormat.Money(decimal.Parse(amount, CultureInfo.InvariantCulture)).ShouldBe(expected);
    }

    [Fact]
    public void SignedMoney_MarksCreditsWithAPlusAndKeepsTheMinusOnDebits()
    {
        LedgerFormat.SignedMoney(50m).ShouldBe("+50.00");
        LedgerFormat.SignedMoney(-20.5m).ShouldBe("-20.50");
    }

    [Fact]
    public void AdjustmentType_NamesCreditsAndDebits()
    {
        LedgerFormat.AdjustmentType(0.01m).ShouldBe("Credit");
        LedgerFormat.AdjustmentType(-0.01m).ShouldBe("Debit");
    }

    [Fact]
    public void Timestamps_AreShownInUtc()
    {
        var twoHoursAhead = new DateTimeOffset(2026, 12, 11, 10, 15, 0, TimeSpan.FromHours(2));

        LedgerFormat.UtcTimestamp(twoHoursAhead).ShouldBe("2026-12-11 08:15:00 UTC");
        LedgerFormat.IsoTimestamp(twoHoursAhead).ShouldBe("2026-12-11T08:15:00Z");
    }
}
