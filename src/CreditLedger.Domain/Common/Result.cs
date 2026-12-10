using System.Diagnostics.CodeAnalysis;
using CreditLedger.Domain.Exceptions;

namespace CreditLedger.Domain.Common;

public sealed class Result<T>
{
    [AllowNull]
    private readonly T _value;

    private Result(T value)
    {
        _value = value;
        Errors = [];
    }

    private Result(IReadOnlyList<Error> errors)
    {
        _value = default;
        Errors = errors;
    }

    public IReadOnlyList<Error> Errors { get; }

    public bool IsSuccess => Errors.Count == 0;

    public T Value => IsSuccess
        ? _value
        : throw DomainExceptions.FailedResultHasNoValue();

    public static Result<T> Success(T value) => new(value);

    public static Result<T> Failure(IReadOnlyList<Error> errors) => errors.Count > 0
        ? new Result<T>(errors)
        : throw DomainExceptions.FailureWithoutErrors(nameof(errors));

    public IEnumerable<Error> ErrorsWithField(string field) => Errors.Select(error => error.WithField(field));

    public static implicit operator Result<T>(T value) => Success(value);

    public static implicit operator Result<T>(Error error) => Failure([error]);
}
