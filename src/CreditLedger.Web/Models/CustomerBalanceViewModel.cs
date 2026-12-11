using CreditLedger.Contracts.Adjustments;
using CreditLedger.Contracts.Balances;

namespace CreditLedger.Web.Models;

public sealed record CustomerBalanceViewModel(BalanceResponse Balance, IReadOnlyList<AdjustmentResponse> RecentAdjustments);
