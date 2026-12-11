using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using CreditLedger.Api.OpenApi;
using CreditLedger.Contracts.Versioning;

namespace CreditLedger.Api.Versioning;

internal static class ApiVersioningSetup
{
    [SuppressMessage(
        "ApiVersioning",
        "AV0016",
        Justification = "Existing callers already post to /ledger/adjustments without an api-version header and must keep getting version 1.0.")]
    public static IServiceCollection AddLedgerApiVersioning(this IServiceCollection services)
    {
        services
            .AddApiVersioning(options =>
            {
                options.DefaultApiVersion = ApiVersionParser.Default.Parse(LedgerApiVersions.V1);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
                options.ApiVersionReader = new HeaderApiVersionReader(LedgerApiVersions.HeaderName);
            })
            .AddMvc()
            .AddApiExplorer(options => options.GroupNameFormat = ApiDocumentation.VersionGroupNameFormat)
            .AddOpenApi(options => options.Document.AddDocumentTransformer((document, _, _) =>
            {
                document.Info.Title = ApiDocumentation.Title;
                return Task.CompletedTask;
            }));

        return services;
    }
}
