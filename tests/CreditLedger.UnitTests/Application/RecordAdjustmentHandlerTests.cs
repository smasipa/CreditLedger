using System.Globalization;
using CreditLedger.Application.Abstractions;
using CreditLedger.Application.Adjustments.RecordAdjustment;
using CreditLedger.Domain.Adjustments;
using CreditLedger.Domain.Common;
using CreditLedger.UnitTests.Builders;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using Shouldly;

namespace CreditLedger.UnitTests.Application;

public sealed class RecordAdjustmentHandlerTests
{
    private readonly IAdjustmentRepository _repository = Substitute.For<IAdjustmentRepository>();
    private readonly FakeTimeProvider _clock = new(AdjustmentBuilder.DefaultRecordedAt);
    private readonly FakeLogger<RecordAdjustmentHandler> _logger = new();
    private readonly RecordAdjustmentHandler _handler;

    public RecordAdjustmentHandlerTests()
    {
        _handler = new RecordAdjustmentHandler(_repository, _clock, _logger);
        _repository
            .AddOrGetExistingAsync(Arg.Any<Adjustment>(), Arg.Any<CancellationToken>())
            .Returns(call => StoredAdjustment.Added(call.Arg<Adjustment>()));
    }

    [Fact]
    public async Task HandleAsync_WithValidCommand_RecordsAdjustmentAtCurrentTime()
    {
        var outcome = await _handler.HandleAsync(RecordAdjustmentCommands.Valid(), CancellationToken.None);

        var recorded = outcome.Value;
        recorded.IsNewlyRecorded.ShouldBeTrue();
        recorded.Adjustment.RecordedAt.ShouldBe(_clock.GetUtcNow());
        recorded.Adjustment.Amount.Value.ShouldBe(50.00m);
        await _repository.Received(1).AddOrGetExistingAsync(recorded.Adjustment, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WhenExternalIdWasAlreadyRecorded_ReturnsOriginalWithoutAddingAgain()
    {
        var original = new AdjustmentBuilder().Build();
        _repository
            .FindByExternalIdAsync(original.ExternalAdjustmentId, Arg.Any<CancellationToken>())
            .Returns(original);

        var outcome = await _handler.HandleAsync(RecordAdjustmentCommands.Valid(), CancellationToken.None);

        outcome.Value.IsNewlyRecorded.ShouldBeFalse();
        outcome.Value.Adjustment.ShouldBeSameAs(original);
        await _repository.DidNotReceive().AddOrGetExistingAsync(Arg.Any<Adjustment>(), Arg.Any<CancellationToken>());
        _logger.Collector.GetSnapshot().ShouldNotContain(record => record.Level >= LogLevel.Warning);
    }

    [Fact]
    public async Task HandleAsync_WhenRepeatedWithDifferentAmount_ReturnsConflictWithoutAddingAgain()
    {
        var original = new AdjustmentBuilder().Build();
        _repository
            .FindByExternalIdAsync(original.ExternalAdjustmentId, Arg.Any<CancellationToken>())
            .Returns(original);

        var outcome = await _handler.HandleAsync(RecordAdjustmentCommands.Valid() with { Amount = 75.00m }, CancellationToken.None);

        var error = outcome.Errors.ShouldHaveSingleItem();
        error.ShouldBe(AdjustmentErrors.ExternalIdUsedForDifferentAdjustment);
        error.Kind.ShouldBe(ErrorKind.Conflict);
        await _repository.DidNotReceive().AddOrGetExistingAsync(Arg.Any<Adjustment>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_WhenRepeatedWithDifferentAmount_LogsWarningWithRecordedAndSubmittedDetails()
    {
        var original = new AdjustmentBuilder().Build();
        _repository
            .FindByExternalIdAsync(original.ExternalAdjustmentId, Arg.Any<CancellationToken>())
            .Returns(original);

        await _handler.HandleAsync(RecordAdjustmentCommands.Valid() with { Amount = 75.00m }, CancellationToken.None);

        var warning = _logger.Collector.GetSnapshot().ShouldHaveSingleItem();
        warning.Level.ShouldBe(LogLevel.Warning);
        warning.GetStructuredStateValue("ExternalAdjustmentId").ShouldBe(original.ExternalAdjustmentId.Value);
        warning.GetStructuredStateValue("SubmittedCustomerId").ShouldBe(original.CustomerId.Value);
        warning.GetStructuredStateValue("RecordedCustomerId").ShouldBe(original.CustomerId.Value);
        warning.GetStructuredStateValue("SubmittedAmount").ShouldBe(75.00m.ToString(CultureInfo.InvariantCulture));
        warning.GetStructuredStateValue("RecordedAmount").ShouldBe(original.Amount.Value.ToString(CultureInfo.InvariantCulture));
    }

    [Fact]
    public async Task HandleAsync_WhenConcurrentRequestWinsTheInsert_ReturnsTheWinnersAdjustment()
    {
        var winner = new AdjustmentBuilder().WithReason("Recorded by the concurrent request").Build();
        _repository
            .FindByExternalIdAsync(winner.ExternalAdjustmentId, Arg.Any<CancellationToken>())
            .Returns((Adjustment?)null);
        _repository
            .AddOrGetExistingAsync(Arg.Any<Adjustment>(), Arg.Any<CancellationToken>())
            .Returns(StoredAdjustment.AlreadyStored(winner));

        var outcome = await _handler.HandleAsync(RecordAdjustmentCommands.Valid(), CancellationToken.None);

        outcome.Value.IsNewlyRecorded.ShouldBeFalse();
        outcome.Value.Adjustment.ShouldBeSameAs(winner);
    }

    [Fact]
    public async Task HandleAsync_WithOccurredAtInTheFuture_RejectsWithBusinessRule()
    {
        var command = RecordAdjustmentCommands.Valid() with { OccurredAt = _clock.GetUtcNow().AddDays(1) };

        var outcome = await _handler.HandleAsync(command, CancellationToken.None);

        outcome.Errors.ShouldHaveSingleItem()
            .ShouldBe(AdjustmentErrors.OccurredInTheFuture);
    }
}
