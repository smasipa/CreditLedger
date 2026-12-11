using System.Net;
using CreditLedger.IntegrationTests.Infrastructure;
using Shouldly;

namespace CreditLedger.IntegrationTests.Viewer;

public sealed class UnreachableApiViewerTests : IDisposable
{
    private readonly LedgerViewerFactory _viewer = new(() => new UnreachableHandler());

    [Fact]
    public async Task Balance_WhenTheApiCannotBeReached_ShowsAFriendlyMessageWith502()
    {
        using var browser = _viewer.CreateClient();

        var response = await browser.GetAsync(ViewerRoutes.Balance("C00123"));

        response.StatusCode.ShouldBe(HttpStatusCode.BadGateway);
        (await response.Content.ReadAsStringAsync()).ShouldContain("The ledger service could not be reached.");
    }

    public void Dispose() => _viewer.Dispose();

    private sealed class UnreachableHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            throw new HttpRequestException("Connection refused");
    }
}
