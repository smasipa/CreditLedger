using CreditLedger.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace CreditLedger.Infrastructure.Health;

internal sealed class MigrationsAppliedHealthCheck(LedgerDbContext dbContext) : IHealthCheck
{
    public const string Name = "ledger-migrations";

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        var pendingMigrations = (await dbContext.Database.GetPendingMigrationsAsync(cancellationToken)).ToArray();

        return pendingMigrations.Length == 0
            ? HealthCheckResult.Healthy()
            : new HealthCheckResult(context.Registration.FailureStatus, PendingMigrationsDescription(pendingMigrations));
    }

    private static string PendingMigrationsDescription(IReadOnlyList<string> pendingMigrations) =>
        $"The ledger database has {pendingMigrations.Count} pending migration(s): {string.Join(", ", pendingMigrations)}";
}
