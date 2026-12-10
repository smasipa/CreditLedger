using CreditLedger.Application.Abstractions;
using CreditLedger.Application.Balances.GetBalance;
using CreditLedger.Domain.Adjustments;
using CreditLedger.Domain.Customers;
using CreditLedger.UnitTests.Builders;
using Microsoft.Extensions.Time.Testing;
using NSubstitute;
using Shouldly;

namespace CreditLedger.UnitTests.Application;

public sealed class GetBalanceHandlerTests
{
    private readonly IAdjustmentRepository _repository = Substitute.For<IAdjustmentRepository>();
    private readonly FakeTimeProvider _clock = new(AdjustmentBuilder.DefaultRecordedAt.AddHours(1));
    private readonly GetBalanceHandler _handler;

    public GetBalanceHandlerTests()
    {
        _handler = new GetBalanceHandler(_repository, _clock);
    }

    [Fact]
    public async Task HandleAsync_ReturnsBalanceFromStoredEntriesAsOfNow()
    {
        Adjustment[] history =
        [
            new AdjustmentBuilder().WithAmount(300.00m).Build(),
            new AdjustmentBuilder().WithAmount(-24.50m).Build(),
        ];
        _repository
            .ListByCustomerAsync(CustomerId.Create(AdjustmentBuilder.DefaultCustomerId).Value, Arg.Any<CancellationToken>())
            .Returns(history);

        var result = await _handler.HandleAsync(new GetBalanceQuery(AdjustmentBuilder.DefaultCustomerId), CancellationToken.None);

        result.Value.Balance.Value.ShouldBe(275.50m);
        result.Value.AsOf.ShouldBe(_clock.GetUtcNow());
    }

    [Fact]
    public async Task HandleAsync_ForCustomerWithoutHistory_ReturnsZero()
    {
        _repository
            .ListByCustomerAsync(Arg.Any<CustomerId>(), Arg.Any<CancellationToken>())
            .Returns([]);

        var result = await _handler.HandleAsync(new GetBalanceQuery("C00404"), CancellationToken.None);

        result.Value.Balance.Value.ShouldBe(0m);
    }
}
