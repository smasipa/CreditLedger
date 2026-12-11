using Microsoft.Extensions.Logging;

namespace CreditLedger.Infrastructure.Logging;

internal static partial class InfrastructureLog
{
    [LoggerMessage(Level = LogLevel.Warning, Message = "Concurrent duplicate of adjustment {ExternalAdjustmentId} was stopped by the unique index")]
    public static partial void ConcurrentDuplicateStopped(this ILogger logger, string externalAdjustmentId);
}
