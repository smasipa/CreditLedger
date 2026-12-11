namespace CreditLedger.Api.OpenApi;

internal static class ApiDocumentation
{
    public const string Title = "Credit Ledger API";
    public const string VersionGroupNameFormat = "'v'VVV";
    public const string DocumentNamePlaceholder = "{documentName}";
    public const string RoutePattern = "/openapi/" + DocumentNamePlaceholder + ".json";

    public static string DocumentUrl(string documentName) =>
        RoutePattern.Replace(DocumentNamePlaceholder, documentName, StringComparison.Ordinal);
}
