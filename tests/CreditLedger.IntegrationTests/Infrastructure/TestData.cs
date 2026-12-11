using CreditLedger.Contracts.Adjustments;

namespace CreditLedger.IntegrationTests.Infrastructure;

internal static class TestData
{
    public static readonly DateTimeOffset OccurredAt = new(2026, 11, 12, 10, 30, 0, TimeSpan.Zero);

    public static string UniqueCustomerId() => $"C-{Guid.NewGuid():N}";

    public static string UniqueExternalAdjustmentId() => $"adj-{Guid.NewGuid():N}";

    public static RecordAdjustmentRequest Adjustment(string customerId, decimal amount) => new()
    {
        ExternalAdjustmentId = UniqueExternalAdjustmentId(),
        CustomerId = customerId,
        Amount = amount,
        Reason = "Return",
        OccurredAt = OccurredAt,
        Notes = "RMA-441",
    };
}
