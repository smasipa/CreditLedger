using CreditLedger.Application.Abstractions;
using CreditLedger.Domain.Adjustments;
using CreditLedger.Domain.Customers;
using Microsoft.EntityFrameworkCore;

namespace CreditLedger.Infrastructure.Persistence.Repositories;

internal sealed class AdjustmentRepository(LedgerDbContext dbContext) : IAdjustmentRepository
{
    public Task<Adjustment?> FindByExternalIdAsync(
        ExternalAdjustmentId externalAdjustmentId,
        CancellationToken cancellationToken) =>
        dbContext.Adjustments
            .AsNoTracking()
            .FirstOrDefaultAsync(adjustment => adjustment.ExternalAdjustmentId == externalAdjustmentId, cancellationToken);

    public async Task<IReadOnlyList<Adjustment>> ListByCustomerAsync(
        CustomerId customerId,
        CancellationToken cancellationToken) =>
        await dbContext.Adjustments
            .AsNoTracking()
            .Where(adjustment => adjustment.CustomerId == customerId)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(Adjustment adjustment, CancellationToken cancellationToken)
    {
        dbContext.Adjustments.Add(adjustment);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
