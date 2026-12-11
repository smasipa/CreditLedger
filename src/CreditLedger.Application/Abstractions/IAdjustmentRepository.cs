using CreditLedger.Domain.Adjustments;
using CreditLedger.Domain.Customers;

namespace CreditLedger.Application.Abstractions;

public interface IAdjustmentRepository
{
    Task<Adjustment?> FindByExternalIdAsync(ExternalAdjustmentId externalAdjustmentId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Adjustment>> ListByCustomerAsync(CustomerId customerId, CancellationToken cancellationToken);

    Task<StoredAdjustment> AddOrGetExistingAsync(Adjustment adjustment, CancellationToken cancellationToken);
}
