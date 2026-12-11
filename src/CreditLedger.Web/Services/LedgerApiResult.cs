using System.Diagnostics.CodeAnalysis;
using CreditLedger.Web.Models;

namespace CreditLedger.Web.Services;

public sealed class LedgerApiResult<T>
    where T : class
{
    private LedgerApiResult(T? value, LedgerApiFailure failure, IReadOnlyList<string> messages)
    {
        Value = value;
        Failure = failure;
        Messages = messages;
    }

    public T? Value { get; }

    public LedgerApiFailure Failure { get; }

    public IReadOnlyList<string> Messages { get; }

    [MemberNotNullWhen(true, nameof(Value))]
    public bool IsSuccess => Failure == LedgerApiFailure.None;

    public static LedgerApiResult<T> Success(T value) => new(value, LedgerApiFailure.None, []);

    public static LedgerApiResult<T> Rejected(IReadOnlyList<string> messages) => new(null, LedgerApiFailure.Rejected, messages);

    public static LedgerApiResult<T> Unavailable() =>
        new(null, LedgerApiFailure.Unavailable, [ViewerMessages.LedgerApiUnavailable]);
}
