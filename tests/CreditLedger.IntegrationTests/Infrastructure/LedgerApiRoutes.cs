namespace CreditLedger.IntegrationTests.Infrastructure;

internal static class LedgerApiRoutes
{
    public const string Adjustments = "/ledger/adjustments";
    public const string LiveHealth = "/health/live";
    public const string ReadyHealth = "/health/ready";

    public static string Adjustment(string externalAdjustmentId) =>
        $"{Adjustments}/{Uri.EscapeDataString(externalAdjustmentId)}";

    public static string Balance(string customerId) =>
        $"/ledger/customers/{Uri.EscapeDataString(customerId)}/balance";

    public static string RecentAdjustments(string customerId) =>
        $"/ledger/customers/{Uri.EscapeDataString(customerId)}/adjustments";

    public static string RecentAdjustments(string customerId, int limit) =>
        $"{RecentAdjustments(customerId)}?limit={limit}";
}
