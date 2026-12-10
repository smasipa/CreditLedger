namespace CreditLedger.Infrastructure.Exceptions;

internal static class InfrastructureExceptions
{
    public static InvalidOperationException ConnectionStringMissing(string name) =>
        new($"Connection string '{name}' is not configured.");
}
