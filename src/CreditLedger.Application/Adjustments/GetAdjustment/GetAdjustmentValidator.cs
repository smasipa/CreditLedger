using CreditLedger.Application.Abstractions.Validation;
using CreditLedger.Domain.Adjustments;
using CreditLedger.Domain.Common;

namespace CreditLedger.Application.Adjustments.GetAdjustment;

internal sealed class GetAdjustmentValidator : IValidator<GetAdjustmentQuery>
{
    public IReadOnlyList<Error> Validate(GetAdjustmentQuery query) =>
        ExternalAdjustmentId.Create(query.ExternalAdjustmentId).ErrorsWithField(nameof(query.ExternalAdjustmentId)).ToArray();
}
