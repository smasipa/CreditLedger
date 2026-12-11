using System.ComponentModel.DataAnnotations;

namespace CreditLedger.Web.Configuration;

public sealed class LedgerApiOptions
{
    public const string SectionName = "LedgerApi";
    public const string ResilienceSectionName = SectionName + ":Resilience";
    public const int MinRecentAdjustmentsToShow = 1;
    public const int MaxRecentAdjustmentsToShow = 100;

    [Required]
    [Url]
    public string BaseUrl { get; set; } = string.Empty;

    [Range(MinRecentAdjustmentsToShow, MaxRecentAdjustmentsToShow)]
    public int RecentAdjustmentsToShow { get; set; } = 10;
}
