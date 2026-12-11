using CreditLedger.Application;
using CreditLedger.Application.Abstractions;
using CreditLedger.Application.Abstractions.Messaging;
using CreditLedger.Application.Adjustments.RecordAdjustment;
using CreditLedger.Application.Balances.GetBalance;
using CreditLedger.Domain.Adjustments;
using CreditLedger.Domain.Customers;
using CreditLedger.UnitTests.Builders;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Shouldly;

namespace CreditLedger.UnitTests.Application.Pipeline;

public sealed class ApplicationPipelineTests
{
    private readonly IAdjustmentRepository _repository = Substitute.For<IAdjustmentRepository>();

    [Fact]
    public async Task RecordAdjustment_WithInvalidCommand_IsStoppedBeforeTheHandlerTouchesTheLedger()
    {
        await using var services = BuildServices();
        await using var scope = services.CreateAsyncScope();
        var handler = scope.ServiceProvider.GetRequiredService<IRequestHandler<RecordAdjustmentCommand, RecordAdjustmentOutcome>>();

        var result = await handler.HandleAsync(new RecordAdjustmentCommand(), CancellationToken.None);

        result.IsSuccess.ShouldBeFalse();
        await _repository.DidNotReceive().FindByExternalIdAsync(Arg.Any<ExternalAdjustmentId>(), Arg.Any<CancellationToken>());
        await _repository.DidNotReceive().AddOrGetExistingAsync(Arg.Any<Adjustment>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RecordAdjustment_WithValidCommand_ReachesTheHandler()
    {
        _repository
            .AddOrGetExistingAsync(Arg.Any<Adjustment>(), Arg.Any<CancellationToken>())
            .Returns(call => StoredAdjustment.Added(call.Arg<Adjustment>()));
        await using var services = BuildServices();
        await using var scope = services.CreateAsyncScope();
        var handler = scope.ServiceProvider.GetRequiredService<IRequestHandler<RecordAdjustmentCommand, RecordAdjustmentOutcome>>();

        var result = await handler.HandleAsync(RecordAdjustmentCommands.Valid(), CancellationToken.None);

        result.Value.IsNewlyRecorded.ShouldBeTrue();
    }

    [Fact]
    public async Task GetBalance_WithBlankCustomerId_IsStoppedBeforeTheHandlerTouchesTheLedger()
    {
        await using var services = BuildServices();
        await using var scope = services.CreateAsyncScope();
        var handler = scope.ServiceProvider.GetRequiredService<IRequestHandler<GetBalanceQuery, CustomerBalance>>();

        var result = await handler.HandleAsync(new GetBalanceQuery(" "), CancellationToken.None);

        result.Errors.ShouldHaveSingleItem().Code.ShouldBe(CustomerIdErrors.Required.Code);
        await _repository.DidNotReceive().ListByCustomerAsync(Arg.Any<CustomerId>(), Arg.Any<CancellationToken>());
    }

    private ServiceProvider BuildServices() =>
        new ServiceCollection()
            .AddSingleton(_repository)
            .AddSingleton(typeof(ILogger<>), typeof(NullLogger<>))
            .AddApplication()
            .BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
}
