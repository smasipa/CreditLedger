using CreditLedger.Application.Abstractions.Messaging;
using CreditLedger.Application.Abstractions.Validation;
using CreditLedger.Domain.Common;

namespace CreditLedger.Application.Pipeline;

internal sealed class ValidationDecorator<TRequest, TResponse>(
    IRequestHandler<TRequest, TResponse> inner,
    IEnumerable<IValidator<TRequest>> validators) : IRequestHandler<TRequest, TResponse>
{
    public Task<Result<TResponse>> HandleAsync(TRequest request, CancellationToken cancellationToken)
    {
        var errors = validators.SelectMany(validator => validator.Validate(request)).ToArray();

        return errors.Length > 0
            ? Task.FromResult(Result<TResponse>.Failure(errors))
            : inner.HandleAsync(request, cancellationToken);
    }
}
