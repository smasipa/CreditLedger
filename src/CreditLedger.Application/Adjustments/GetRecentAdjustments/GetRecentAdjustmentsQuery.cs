namespace CreditLedger.Application.Adjustments.GetRecentAdjustments;

public sealed record GetRecentAdjustmentsQuery(string? CustomerId, int? Limit)
{
    public const int MinLimit = 1;
    public const int DefaultLimit = 10;
    public const int MaxLimit = 100;
}
