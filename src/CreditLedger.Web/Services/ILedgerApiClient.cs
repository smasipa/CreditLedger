using CreditLedger.Contracts.Adjustments;
using CreditLedger.Contracts.Balances;

namespace CreditLedger.Web.Services;

public interface ILedgerApiClient
{
    Task<LedgerApiResult<BalanceResponse>> GetBalanceAsync(string customerId, CancellationToken cancellationToken);

    Task<LedgerApiResult<IReadOnlyList<AdjustmentResponse>>> GetRecentAdjustmentsAsync(
        string customerId,
        int limit,
        CancellationToken cancellationToken);
}
