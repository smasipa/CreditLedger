namespace CreditLedger.Web.Routing;

internal static class WebRoutes
{
    public const string Home = "";
    public const string HomeName = "home";

    public const string CustomerLookup = "customers";
    public const string CustomerLookupName = "customer-lookup";

    public const string CustomerBalance = "customers/{customerId}/balance";
    public const string CustomerBalanceName = "customer-balance";

    public const string Error = "error";
    public const string ErrorPath = "/" + Error;
}
