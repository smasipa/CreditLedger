using System.Net;
using CreditLedger.IntegrationTests.Infrastructure;
using Shouldly;

namespace CreditLedger.IntegrationTests.Api;

[Collection(LedgerApiCollection.Name)]
public sealed class VersioningApiTests(LedgerApiFactory factory)
{
    private const string VersionHeader = "api-version";
    private const string SupportedVersionsHeader = "api-supported-versions";

    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Request_WithoutVersionHeader_IsServedByVersion1()
    {
        var response = await _client.GetAsync(LedgerApiRoutes.Balance(TestData.UniqueCustomerId()));

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        response.Headers.GetValues(SupportedVersionsHeader).ShouldBe(["1.0"]);
    }

    [Fact]
    public async Task Request_WithVersion1Header_Succeeds()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, LedgerApiRoutes.Balance(TestData.UniqueCustomerId()));
        request.Headers.Add(VersionHeader, "1.0");

        var response = await _client.SendAsync(request);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Request_WithUnsupportedVersion_Returns400()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, LedgerApiRoutes.Balance(TestData.UniqueCustomerId()));
        request.Headers.Add(VersionHeader, "9.0");

        var response = await _client.SendAsync(request);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }
}
