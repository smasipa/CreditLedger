namespace CreditLedger.Api.Routing;

internal static class ApiRoutes
{
    public const string Root = "ledger";
    public const string Adjustments = Root + "/adjustments";
    public const string Customers = Root + "/customers";

    public const string ByExternalAdjustmentId = "{externalAdjustmentId}";
    public const string CustomerBalance = "{customerId}/balance";
    public const string CustomerAdjustments = "{customerId}/adjustments";

    public const string LiveHealth = "/health/live";
    public const string ReadyHealth = "/health/ready";
}
