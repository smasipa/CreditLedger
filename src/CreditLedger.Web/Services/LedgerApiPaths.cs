using System.Globalization;

namespace CreditLedger.Web.Services;

internal static class LedgerApiPaths
{
    private const string Customers = "ledger/customers";

    public static string CustomerBalance(string customerId) =>
        $"{Customers}/{Uri.EscapeDataString(customerId)}/balance";

    public static string RecentAdjustments(string customerId, int limit) =>
        $"{Customers}/{Uri.EscapeDataString(customerId)}/adjustments?limit={limit.ToString(CultureInfo.InvariantCulture)}";
}
