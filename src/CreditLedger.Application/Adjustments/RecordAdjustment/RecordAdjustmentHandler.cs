using CreditLedger.Application.Abstractions;
using CreditLedger.Application.Abstractions.Messaging;
using CreditLedger.Application.Exceptions;
using CreditLedger.Application.Logging;
using CreditLedger.Domain.Adjustments;
using CreditLedger.Domain.Common;
using CreditLedger.Domain.Customers;
using Microsoft.Extensions.Logging;

namespace CreditLedger.Application.Adjustments.RecordAdjustment;

internal sealed class RecordAdjustmentHandler(
    IAdjustmentRepository adjustments,
    TimeProvider timeProvider,
    ILogger<RecordAdjustmentHandler> logger) : IRequestHandler<RecordAdjustmentCommand, RecordAdjustmentOutcome>
{
    public async Task<Result<RecordAdjustmentOutcome>> HandleAsync(
        RecordAdjustmentCommand command,
        CancellationToken cancellationToken)
    {
        var input = ReadValidatedInput(command);

        var existing = await adjustments.FindByExternalIdAsync(input.ExternalAdjustmentId, cancellationToken);
        if (existing is not null)
        {
            logger.AdjustmentAlreadyRecorded(existing.ExternalAdjustmentId.Value);
            return RecordAdjustmentOutcome.AlreadyRecorded(existing);
        }

        var adjustment = Adjustment.Record(
            input.ExternalAdjustmentId,
            input.CustomerId,
            input.Amount,
            input.Reason,
            input.Notes,
            occurredAt: input.OccurredAt,
            recordedAt: timeProvider.GetUtcNow());

        if (!adjustment.IsSuccess)
        {
            return Result<RecordAdjustmentOutcome>.Failure(adjustment.Errors);
        }

        await adjustments.AddAsync(adjustment.Value, cancellationToken);

        logger.AdjustmentRecorded(adjustment.Value.ExternalAdjustmentId.Value, adjustment.Value.CustomerId.Value);
        return RecordAdjustmentOutcome.Recorded(adjustment.Value);
    }

    private static ValidatedInput ReadValidatedInput(RecordAdjustmentCommand command)
    {
        var amount = command.Amount ?? throw ApplicationExceptions.NotValidated(command, nameof(command.Amount));
        var occurredAt = command.OccurredAt ?? throw ApplicationExceptions.NotValidated(command, nameof(command.OccurredAt));

        return new ValidatedInput(
            ExternalAdjustmentId.Create(command.ExternalAdjustmentId).Value,
            CustomerId.Create(command.CustomerId).Value,
            Money.Create(amount).Value,
            AdjustmentReason.Create(command.Reason).Value,
            AdjustmentNotes.Create(command.Notes).Value,
            occurredAt);
    }

    private sealed record ValidatedInput(
        ExternalAdjustmentId ExternalAdjustmentId,
        CustomerId CustomerId,
        Money Amount,
        AdjustmentReason Reason,
        AdjustmentNotes Notes,
        DateTimeOffset OccurredAt);
}
