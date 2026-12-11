using CreditLedger.Application.Adjustments.GetAdjustment;
using CreditLedger.Application.Adjustments.GetRecentAdjustments;
using CreditLedger.Application.Adjustments.RecordAdjustment;
using CreditLedger.Application.Balances.GetBalance;
using CreditLedger.Application.Pipeline;
using CreditLedger.Domain.Adjustments;
using CreditLedger.Domain.Customers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CreditLedger.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);

        return services
            .AddValidatedHandler<RecordAdjustmentCommand, RecordAdjustmentOutcome, RecordAdjustmentHandler, RecordAdjustmentValidator>()
            .AddValidatedHandler<GetAdjustmentQuery, Adjustment, GetAdjustmentHandler, GetAdjustmentValidator>()
            .AddValidatedHandler<GetRecentAdjustmentsQuery, IReadOnlyList<Adjustment>, GetRecentAdjustmentsHandler, GetRecentAdjustmentsValidator>()
            .AddValidatedHandler<GetBalanceQuery, CustomerBalance, GetBalanceHandler, GetBalanceValidator>();
    }
}
