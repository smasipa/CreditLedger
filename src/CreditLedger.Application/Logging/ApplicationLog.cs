using Microsoft.Extensions.Logging;

namespace CreditLedger.Application.Logging;

internal static partial class ApplicationLog
{
    [LoggerMessage(Level = LogLevel.Information, Message = "Recorded adjustment {ExternalAdjustmentId} for customer {CustomerId}")]
    public static partial void AdjustmentRecorded(this ILogger logger, string externalAdjustmentId, string customerId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Adjustment {ExternalAdjustmentId} was already recorded; returning the original")]
    public static partial void AdjustmentAlreadyRecorded(this ILogger logger, string externalAdjustmentId);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Adjustment {ExternalAdjustmentId} was resubmitted for customer {SubmittedCustomerId} with amount {SubmittedAmount}, but it is recorded for customer {RecordedCustomerId} with amount {RecordedAmount}; rejected as a conflict")]
    public static partial void ConflictingResubmissionRejected(
        this ILogger logger,
        string externalAdjustmentId,
        string submittedCustomerId,
        decimal submittedAmount,
        string recordedCustomerId,
        decimal recordedAmount);
}
