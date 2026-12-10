namespace CreditLedger.Domain.Common;

public sealed class Error(string code, string message, ErrorKind kind, string? field = null)
{
    public string Code { get; } = code;

    public string Message { get; } = message;

    public ErrorKind Kind { get; } = kind;

    public string? Field { get; } = field;

    public static Error Validation(string code, string message, string? field = null) =>
        new(code, message, ErrorKind.Validation, field);

    public static Error NotFound(string code, string message) =>
        new(code, message, ErrorKind.NotFound);

    public static Error Conflict(string code, string message, string? field = null) =>
        new(code, message, ErrorKind.Conflict, field);

    public static Error BusinessRule(string code, string message, string? field = null) =>
        new(code, message, ErrorKind.BusinessRule, field);

    public Error WithField(string field) => new(Code, Message, Kind, field);
}
