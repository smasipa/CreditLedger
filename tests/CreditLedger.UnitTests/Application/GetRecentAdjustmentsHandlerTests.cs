using CreditLedger.Application.Abstractions;
using CreditLedger.Application.Adjustments.GetRecentAdjustments;
using CreditLedger.Domain.Adjustments;
using CreditLedger.Domain.Customers;
using CreditLedger.UnitTests.Builders;
using NSubstitute;
using Shouldly;

namespace CreditLedger.UnitTests.Application;

public sealed class GetRecentAdjustmentsHandlerTests
{
    private static readonly CustomerId Customer = CustomerId.Create(AdjustmentBuilder.DefaultCustomerId).Value;

    private readonly IAdjustmentRepository _repository = Substitute.For<IAdjustmentRepository>();
    private readonly GetRecentAdjustmentsHandler _handler;

    public GetRecentAdjustmentsHandlerTests()
    {
        _handler = new GetRecentAdjustmentsHandler(_repository);
    }

    [Fact]
    public async Task HandleAsync_WithoutLimit_AsksForTheDefaultNumberAndReturnsThem()
    {
        Adjustment[] recent = [new AdjustmentBuilder().Build()];
        _repository
            .ListRecentByCustomerAsync(Customer, GetRecentAdjustmentsQuery.DefaultLimit, Arg.Any<CancellationToken>())
            .Returns(recent);

        var result = await _handler.HandleAsync(
            new GetRecentAdjustmentsQuery(AdjustmentBuilder.DefaultCustomerId, Limit: null),
            CancellationToken.None);

        result.Value.ShouldBe(recent);
    }

    [Fact]
    public async Task HandleAsync_WithLimit_PassesItToTheRepository()
    {
        _repository
            .ListRecentByCustomerAsync(Arg.Any<CustomerId>(), Arg.Any<int>(), Arg.Any<CancellationToken>())
            .Returns([]);

        var result = await _handler.HandleAsync(
            new GetRecentAdjustmentsQuery($" {AdjustmentBuilder.DefaultCustomerId} ", Limit: 3),
            CancellationToken.None);

        result.Value.ShouldBeEmpty();
        await _repository.Received(1).ListRecentByCustomerAsync(Customer, 3, Arg.Any<CancellationToken>());
    }
}
