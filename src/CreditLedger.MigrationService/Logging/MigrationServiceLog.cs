using Microsoft.Extensions.Logging;

namespace CreditLedger.MigrationService.Logging;

internal static partial class MigrationServiceLog
{
    [LoggerMessage(Level = LogLevel.Information, Message = "The ledger database is already up to date")]
    public static partial void DatabaseAlreadyUpToDate(this ILogger logger);

    [LoggerMessage(Level = LogLevel.Information, Message = "Applied {Count} migration(s) to the ledger database: {Migrations}")]
    public static partial void MigrationsApplied(this ILogger logger, int count, IReadOnlyList<string> migrations);

    [LoggerMessage(Level = LogLevel.Critical, Message = "Migrating the ledger database failed")]
    public static partial void MigrationFailed(this ILogger logger, Exception exception);
}
