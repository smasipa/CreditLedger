using CreditLedger.Application.Abstractions.Validation;
using CreditLedger.Domain.Adjustments;
using CreditLedger.Domain.Common;
using CreditLedger.Domain.Customers;

namespace CreditLedger.Application.Adjustments.RecordAdjustment;

internal sealed class RecordAdjustmentValidator : IValidator<RecordAdjustmentCommand>
{
    public IReadOnlyList<Error> Validate(RecordAdjustmentCommand command) =>
    [
        .. ExternalAdjustmentId.Create(command.ExternalAdjustmentId).ErrorsWithField(nameof(command.ExternalAdjustmentId)),
        .. CustomerId.Create(command.CustomerId).ErrorsWithField(nameof(command.CustomerId)),
        .. AmountErrors(command.Amount),
        .. AdjustmentReason.Create(command.Reason).ErrorsWithField(nameof(command.Reason)),
        .. AdjustmentNotes.Create(command.Notes).ErrorsWithField(nameof(command.Notes)),
        .. OccurredAtErrors(command.OccurredAt),
    ];

    private static IEnumerable<Error> AmountErrors(decimal? amount) =>
        amount.HasValue
            ? Money.Create(amount.Value).ErrorsWithField(nameof(RecordAdjustmentCommand.Amount))
            : [RecordAdjustmentErrors.AmountRequired];

    private static IEnumerable<Error> OccurredAtErrors(DateTimeOffset? occurredAt) =>
        occurredAt.HasValue ? [] : [RecordAdjustmentErrors.OccurredAtRequired];
}
