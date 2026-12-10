using CreditLedger.Application.Abstractions;
using CreditLedger.Application.Abstractions.Messaging;
using CreditLedger.Domain.Adjustments;
using CreditLedger.Domain.Common;

namespace CreditLedger.Application.Adjustments.GetAdjustment;

internal sealed class GetAdjustmentHandler(IAdjustmentRepository adjustments)
    : IRequestHandler<GetAdjustmentQuery, Adjustment>
{
    public async Task<Result<Adjustment>> HandleAsync(GetAdjustmentQuery query, CancellationToken cancellationToken)
    {
        var externalAdjustmentId = ExternalAdjustmentId.Create(query.ExternalAdjustmentId).Value;

        var adjustment = await adjustments.FindByExternalIdAsync(externalAdjustmentId, cancellationToken);

        return adjustment is null ? AdjustmentErrors.NotFound : adjustment;
    }
}
