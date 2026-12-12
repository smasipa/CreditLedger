using CreditLedger.Application.Abstractions;
using CreditLedger.Infrastructure.Exceptions;
using CreditLedger.Infrastructure.Health;
using CreditLedger.Infrastructure.Persistence;
using CreditLedger.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CreditLedger.Infrastructure;

public static class DependencyInjection
{
    public const string ConnectionStringName = "LedgerDb";
    public const string ConnectionStringConfigurationKey = "ConnectionStrings:" + ConnectionStringName;

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName)
            ?? throw InfrastructureExceptions.ConnectionStringMissing(ConnectionStringName);

        services.AddDbContext<LedgerDbContext>(options => options
            .UseSqlServer(connectionString)
            .ConfigureWarnings(warnings => warnings.Log(
                (CoreEventId.SaveChangesFailed, LogLevel.Information),
                (RelationalEventId.CommandError, LogLevel.Information))));
        services.AddScoped<IAdjustmentRepository, AdjustmentRepository>();

        services.AddHealthChecks()
            .AddDbContextCheck<LedgerDbContext>(tags: [HealthCheckTags.Ready])
            .AddCheck<MigrationsAppliedHealthCheck>(MigrationsAppliedHealthCheck.Name, tags: [HealthCheckTags.Ready]);

        return services;
    }

    public static async Task<IReadOnlyList<string>> MigrateLedgerDatabaseAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<LedgerDbContext>();

        var pendingMigrations = (await dbContext.Database.GetPendingMigrationsAsync(cancellationToken)).ToArray();
        await dbContext.Database.MigrateAsync(cancellationToken);

        return pendingMigrations;
    }
}
