namespace CreditLedger.IntegrationTests.Infrastructure;

internal static class LedgerApiRoutes
{
    public const string Adjustments = "/ledger/adjustments";

    public static string Adjustment(string externalAdjustmentId) =>
        $"{Adjustments}/{Uri.EscapeDataString(externalAdjustmentId)}";

    public static string Balance(string customerId) =>
        $"/ledger/customers/{Uri.EscapeDataString(customerId)}/balance";
}
