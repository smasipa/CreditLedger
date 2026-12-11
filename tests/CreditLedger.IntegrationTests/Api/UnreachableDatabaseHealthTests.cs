using System.Net;
using CreditLedger.IntegrationTests.Infrastructure;
using Shouldly;

namespace CreditLedger.IntegrationTests.Api;

public sealed class UnreachableDatabaseHealthTests : IDisposable
{
    private readonly UnreachableDatabaseApiFactory _factory = new();

    [Fact]
    public async Task Live_WithDatabaseDown_StillReportsHealthy()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync(LedgerApiRoutes.LiveHealth);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Ready_WithDatabaseDown_ReportsServiceUnavailable()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync(LedgerApiRoutes.ReadyHealth);

        response.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
    }

    public void Dispose() => _factory.Dispose();
}
