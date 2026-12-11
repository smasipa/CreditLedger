namespace CreditLedger.IntegrationTests.Infrastructure;

internal static class ViewerRoutes
{
    public const string Home = "/";

    public static string Lookup(string customerId) => $"/customers?customerId={Uri.EscapeDataString(customerId)}";

    public static string Balance(string customerId) => $"/customers/{Uri.EscapeDataString(customerId)}/balance";
}
