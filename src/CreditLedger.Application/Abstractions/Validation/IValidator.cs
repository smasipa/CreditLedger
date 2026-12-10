using CreditLedger.Domain.Common;

namespace CreditLedger.Application.Abstractions.Validation;

public interface IValidator<in TRequest>
{
    IReadOnlyList<Error> Validate(TRequest request);
}
