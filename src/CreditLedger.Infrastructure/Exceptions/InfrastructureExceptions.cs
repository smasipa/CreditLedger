using CreditLedger.Domain.Adjustments;

namespace CreditLedger.Infrastructure.Exceptions;

internal static class InfrastructureExceptions
{
    public static InvalidOperationException ConnectionStringMissing(string name) =>
        new($"Connection string '{name}' is not configured.");

    public static InvalidOperationException DuplicateNotReadBack(ExternalAdjustmentId externalAdjustmentId) =>
        new($"Adjustment {externalAdjustmentId} was rejected as a duplicate but could not be read back.");
}
