namespace CreditLedger.Domain.Exceptions;

internal static class DomainExceptions
{
    public static InvalidOperationException FailedResultHasNoValue() =>
        new("A failed result has no value.");

    public static ArgumentException FailureWithoutErrors(string parameterName) =>
        new("A failed result needs at least one error.", parameterName);
}
