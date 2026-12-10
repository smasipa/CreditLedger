using CreditLedger.Application.Adjustments.RecordAdjustment;
using CreditLedger.Domain.Adjustments;
using CreditLedger.Domain.Common;
using CreditLedger.UnitTests.Builders;
using Shouldly;

namespace CreditLedger.UnitTests.Application;

public sealed class RecordAdjustmentValidatorTests
{
    private readonly RecordAdjustmentValidator _validator = new();

    [Fact]
    public void Validate_WithCompleteCommand_ReportsNothing()
    {
        _validator.Validate(RecordAdjustmentCommands.Valid()).ShouldBeEmpty();
    }

    [Fact]
    public void Validate_WithMissingFields_ReportsAnErrorForEachField()
    {
        var errors = _validator.Validate(new RecordAdjustmentCommand());

        errors.Select(error => error.Field).ShouldBe(
        [
            nameof(RecordAdjustmentCommand.ExternalAdjustmentId),
            nameof(RecordAdjustmentCommand.CustomerId),
            nameof(RecordAdjustmentCommand.Amount),
            nameof(RecordAdjustmentCommand.Reason),
            nameof(RecordAdjustmentCommand.OccurredAt),
        ],
        ignoreOrder: true);
        errors.ShouldAllBe(error => error.Kind == ErrorKind.Validation);
    }

    [Fact]
    public void Validate_WithAmountThatHasTooManyDecimalPlaces_RejectsIt()
    {
        var errors = _validator.Validate(RecordAdjustmentCommands.Valid() with { Amount = 50.005m });

        var error = errors.ShouldHaveSingleItem();
        error.Code.ShouldBe(MoneyErrors.TooManyDecimalPlaces.Code);
        error.Field.ShouldBe(nameof(RecordAdjustmentCommand.Amount));
    }

    [Fact]
    public void Validate_WithOccurredAtInTheFuture_LeavesTheBusinessRuleToTheDomain()
    {
        var command = RecordAdjustmentCommands.Valid() with { OccurredAt = DateTimeOffset.MaxValue };

        _validator.Validate(command).ShouldBeEmpty();
    }

    [Fact]
    public void Validate_WithReasonAndNotesTooLong_ReportsBothInOneGo()
    {
        var command = RecordAdjustmentCommands.Valid() with
        {
            Reason = new string('r', AdjustmentReason.MaxLength + 1),
            Notes = new string('n', AdjustmentNotes.MaxLength + 1),
        };

        var errors = _validator.Validate(command);

        errors.Select(error => (error.Code, error.Field)).ShouldBe(
        [
            (AdjustmentReasonErrors.TooLong.Code, nameof(RecordAdjustmentCommand.Reason)),
            (AdjustmentNotesErrors.TooLong.Code, nameof(RecordAdjustmentCommand.Notes)),
        ],
        ignoreOrder: true);
    }
}
