using CreditLedger.Application.Adjustments.RecordAdjustment;
using CreditLedger.Contracts.Adjustments;
using CreditLedger.Contracts.Balances;
using CreditLedger.Domain.Adjustments;
using CreditLedger.Domain.Customers;

namespace CreditLedger.Api.Mapping;

internal static class LedgerMappings
{
    public static RecordAdjustmentCommand ToCommand(this RecordAdjustmentRequest request) => new()
    {
        ExternalAdjustmentId = request.ExternalAdjustmentId,
        CustomerId = request.CustomerId,
        Amount = request.Amount,
        Reason = request.Reason,
        OccurredAt = request.OccurredAt,
        Notes = request.Notes,
    };

    public static AdjustmentResponse ToResponse(this Adjustment adjustment) => new(
        adjustment.ExternalAdjustmentId.Value,
        adjustment.CustomerId.Value,
        adjustment.Amount.Value,
        adjustment.Reason,
        adjustment.Notes,
        adjustment.OccurredAt,
        adjustment.RecordedAt);

    public static BalanceResponse ToResponse(this CustomerBalance balance) => new(
        balance.CustomerId.Value,
        balance.Balance.Value,
        balance.AsOf);
}
