using System.Net;
using System.Net.Http.Json;
using CreditLedger.Contracts.Balances;
using CreditLedger.IntegrationTests.Infrastructure;
using Shouldly;

namespace CreditLedger.IntegrationTests.Api;

[Collection(LedgerApiCollection.Name)]
public sealed class BalanceApiTests(LedgerApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Get_ForCustomerWithoutHistory_ReturnsZero()
    {
        var balance = await GetBalanceAsync(_client, TestData.UniqueCustomerId());

        balance.Balance.ShouldBe(0m);
    }

    [Fact]
    public async Task Get_AfterCreditsAndDebits_ReturnsNetBalanceAsOfNowInUtc()
    {
        var customerId = TestData.UniqueCustomerId();
        foreach (var amount in new[] { 300.00m, -24.50m })
        {
            var response = await _client.PostAsJsonAsync(LedgerApiRoutes.Adjustments, TestData.Adjustment(customerId, amount));
            response.StatusCode.ShouldBe(HttpStatusCode.Created);
        }

        var before = DateTimeOffset.UtcNow;
        var balance = await GetBalanceAsync(_client, customerId);

        balance.CustomerId.ShouldBe(customerId);
        balance.Balance.ShouldBe(275.50m);
        balance.AsOf.ShouldBeGreaterThanOrEqualTo(before);
        balance.AsOf.Offset.ShouldBe(TimeSpan.Zero);
    }

    [Fact]
    public async Task Get_WithCustomerIdInDifferentCase_ReturnsTheSameBalance()
    {
        var customerId = TestData.UniqueCustomerId();
        var response = await _client.PostAsJsonAsync(LedgerApiRoutes.Adjustments, TestData.Adjustment(customerId, 80.00m));
        response.StatusCode.ShouldBe(HttpStatusCode.Created);

        var balance = await GetBalanceAsync(_client, customerId.ToUpperInvariant());

        balance.Balance.ShouldBe(80.00m);
    }

    internal static async Task<BalanceResponse> GetBalanceAsync(HttpClient client, string customerId)
    {
        var response = await client.GetAsync(LedgerApiRoutes.Balance(customerId));
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        return (await response.Content.ReadFromJsonAsync<BalanceResponse>()).ShouldNotBeNull();
    }
}
