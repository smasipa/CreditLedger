namespace CreditLedger.Application.Exceptions;

internal static class ApplicationExceptions
{
    public static InvalidOperationException NotValidated(object request, string field) =>
        new($"{request.GetType().Name}.{field} reached its handler without passing validation.");
}
