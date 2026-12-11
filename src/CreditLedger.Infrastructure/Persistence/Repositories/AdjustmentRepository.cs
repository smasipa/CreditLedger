using CreditLedger.Application.Abstractions;
using CreditLedger.Domain.Adjustments;
using CreditLedger.Domain.Customers;
using CreditLedger.Infrastructure.Exceptions;
using CreditLedger.Infrastructure.Logging;
using CreditLedger.Infrastructure.Persistence.Configurations;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CreditLedger.Infrastructure.Persistence.Repositories;

internal sealed class AdjustmentRepository(
    LedgerDbContext dbContext,
    ILogger<AdjustmentRepository> logger) : IAdjustmentRepository
{
    public Task<Adjustment?> FindByExternalIdAsync(
        ExternalAdjustmentId externalAdjustmentId,
        CancellationToken cancellationToken) =>
        dbContext.Adjustments
            .AsNoTracking()
            .SingleOrDefaultAsync(adjustment => adjustment.ExternalAdjustmentId == externalAdjustmentId, cancellationToken);

    public async Task<IReadOnlyList<Adjustment>> ListByCustomerAsync(
        CustomerId customerId,
        CancellationToken cancellationToken) =>
        await dbContext.Adjustments
            .AsNoTracking()
            .Where(adjustment => adjustment.CustomerId == customerId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Adjustment>> ListRecentByCustomerAsync(
        CustomerId customerId,
        int limit,
        CancellationToken cancellationToken) =>
        await dbContext.Adjustments
            .AsNoTracking()
            .Where(adjustment => adjustment.CustomerId == customerId)
            .OrderByDescending(adjustment => adjustment.OccurredAt)
            .ThenByDescending(adjustment => adjustment.RecordedAt)
            .ThenByDescending(adjustment => adjustment.Id)
            .Take(limit)
            .ToListAsync(cancellationToken);

    public async Task<StoredAdjustment> AddOrGetExistingAsync(Adjustment adjustment, CancellationToken cancellationToken)
    {
        dbContext.Adjustments.Add(adjustment);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return StoredAdjustment.Added(adjustment);
        }
        catch (DbUpdateException exception) when (IsDuplicateExternalAdjustmentId(exception))
        {
            dbContext.ChangeTracker.Clear();
        }

        var winner = await FindByExternalIdAsync(adjustment.ExternalAdjustmentId, cancellationToken)
            ?? throw InfrastructureExceptions.DuplicateNotReadBack(adjustment.ExternalAdjustmentId);

        logger.ConcurrentDuplicateStopped(adjustment.ExternalAdjustmentId.Value);
        return StoredAdjustment.AlreadyStored(winner);
    }

    private static bool IsDuplicateExternalAdjustmentId(DbUpdateException exception)
    {
        if (exception.InnerException is not SqlException sqlException)
        {
            return false;
        }

        var isDuplicateKey = sqlException.Number == SqlServerErrorNumbers.DuplicateKeyInUniqueIndex
            || sqlException.Number == SqlServerErrorNumbers.DuplicateKeyInUniqueConstraint;

        return isDuplicateKey
            && sqlException.Message.Contains(AdjustmentConfiguration.UniqueExternalAdjustmentIdIndexName, StringComparison.Ordinal);
    }
}
