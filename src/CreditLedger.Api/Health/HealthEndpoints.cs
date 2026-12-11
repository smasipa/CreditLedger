using CreditLedger.Api.Routing;
using CreditLedger.Infrastructure.Health;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace CreditLedger.Api.Health;

internal static class HealthEndpoints
{
    public static IEndpointRouteBuilder MapLedgerHealthChecks(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapHealthChecks(ApiRoutes.LiveHealth, new HealthCheckOptions
        {
            Predicate = _ => false,
        });

        endpoints.MapHealthChecks(ApiRoutes.ReadyHealth, new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains(HealthCheckTags.Ready),
        });

        return endpoints;
    }
}
