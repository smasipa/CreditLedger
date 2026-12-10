using CreditLedger.Domain.Common;

namespace CreditLedger.Application.Abstractions.Messaging;

public interface IRequestHandler<in TRequest, TResponse>
{
    Task<Result<TResponse>> HandleAsync(TRequest request, CancellationToken cancellationToken);
}
