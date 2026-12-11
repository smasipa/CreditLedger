using System.Net;
using System.Net.Http.Json;
using CreditLedger.Contracts.Adjustments;
using CreditLedger.IntegrationTests.Infrastructure;
using Shouldly;

namespace CreditLedger.IntegrationTests.Api;

[Collection(LedgerApiCollection.Name)]
public sealed class RecentAdjustmentsApiTests(LedgerApiFactory factory)
{
    private const string LimitOutOfRangeCode = "adjustment.limit_out_of_range";

    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Get_ForCustomerWithoutHistory_ReturnsEmptyList()
    {
        var response = await _client.GetAsync(LedgerApiRoutes.RecentAdjustments(TestData.UniqueCustomerId()));

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await response.Content.ReadFromJsonAsync<AdjustmentResponse[]>()).ShouldNotBeNull().ShouldBeEmpty();
    }

    [Fact]
    public async Task Get_ReturnsNewestOccurredFirstUpToTheLimit()
    {
        var customerId = TestData.UniqueCustomerId();
        var oldest = TestData.Adjustment(customerId, 10m) with { OccurredAt = TestData.OccurredAt.AddDays(-2) };
        var newest = TestData.Adjustment(customerId, -5m) with { OccurredAt = TestData.OccurredAt };
        var middle = TestData.Adjustment(customerId, 7.25m) with { OccurredAt = TestData.OccurredAt.AddDays(-1) };
        foreach (var adjustment in new[] { oldest, newest, middle })
        {
            (await _client.PostAsJsonAsync(LedgerApiRoutes.Adjustments, adjustment)).StatusCode.ShouldBe(HttpStatusCode.Created);
        }

        var response = await _client.GetAsync(LedgerApiRoutes.RecentAdjustments(customerId, limit: 2));

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var recent = (await response.Content.ReadFromJsonAsync<AdjustmentResponse[]>()).ShouldNotBeNull();
        recent.Select(adjustment => adjustment.ExternalAdjustmentId).ShouldBe([newest.ExternalAdjustmentId, middle.ExternalAdjustmentId]);
    }

    [Fact]
    public async Task Get_WithLimitOutOfRange_Returns400WithErrorCode()
    {
        var response = await _client.GetAsync(LedgerApiRoutes.RecentAdjustments(TestData.UniqueCustomerId(), limit: 0));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await response.ReadErrorCodesAsync()).ShouldBe([LimitOutOfRangeCode]);
    }
}
