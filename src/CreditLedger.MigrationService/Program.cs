using CreditLedger.Infrastructure;
using CreditLedger.MigrationService;
using CreditLedger.MigrationService.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory,
});

builder.Services.AddInfrastructure(builder.Configuration);

using var host = builder.Build();
var logger = host.Services.GetRequiredService<ILogger<Program>>();

try
{
    var appliedMigrations = await host.Services.MigrateLedgerDatabaseAsync();

    if (appliedMigrations.Count == 0)
    {
        logger.DatabaseAlreadyUpToDate();
    }
    else
    {
        logger.MigrationsApplied(appliedMigrations.Count, appliedMigrations);
    }

    return ExitCodes.Success;
}
catch (Exception exception)
{
    logger.MigrationFailed(exception);
    return ExitCodes.Failure;
}
