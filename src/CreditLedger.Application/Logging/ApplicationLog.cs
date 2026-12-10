using Microsoft.Extensions.Logging;

namespace CreditLedger.Application.Logging;

internal static partial class ApplicationLog
{
    [LoggerMessage(Level = LogLevel.Information, Message = "Recorded adjustment {ExternalAdjustmentId} for customer {CustomerId}")]
    public static partial void AdjustmentRecorded(this ILogger logger, string externalAdjustmentId, string customerId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Adjustment {ExternalAdjustmentId} was already recorded; returning the original")]
    public static partial void AdjustmentAlreadyRecorded(this ILogger logger, string externalAdjustmentId);
}
