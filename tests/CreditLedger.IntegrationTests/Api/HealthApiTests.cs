using System.Net;
using CreditLedger.IntegrationTests.Infrastructure;
using Shouldly;

namespace CreditLedger.IntegrationTests.Api;

[Collection(LedgerApiCollection.Name)]
public sealed class HealthApiTests(LedgerApiFactory factory)
{
    private const string Healthy = "Healthy";

    private readonly HttpClient _client = factory.CreateClient();

    [Theory]
    [InlineData(LedgerApiRoutes.LiveHealth)]
    [InlineData(LedgerApiRoutes.ReadyHealth)]
    public async Task Get_WithDatabaseAvailable_ReportsHealthy(string route)
    {
        var response = await _client.GetAsync(route);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync()).ShouldBe(Healthy);
    }
}
