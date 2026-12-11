using System.Net;
using System.Net.Http.Json;
using CreditLedger.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;

namespace CreditLedger.IntegrationTests.Viewer;

[Collection(LedgerApiCollection.Name)]
public sealed class BalanceViewerTests : IDisposable
{
    private readonly HttpClient _api;
    private readonly LedgerViewerFactory _viewer;
    private readonly HttpClient _browser;

    public BalanceViewerTests(LedgerApiFactory api)
    {
        _api = api.CreateClient();
        _viewer = new LedgerViewerFactory(() => api.Server.CreateHandler());
        _browser = _viewer.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
    }

    [Fact]
    public async Task Home_ShowsTheCustomerLookupForm()
    {
        var response = await _browser.GetAsync(ViewerRoutes.Home);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync()).ShouldContain("name=\"customerId\"");
    }

    [Fact]
    public async Task Lookup_WithCustomerId_RedirectsToThatCustomersBalance()
    {
        var response = await _browser.GetAsync(ViewerRoutes.Lookup(" C00123 "));

        response.StatusCode.ShouldBe(HttpStatusCode.Redirect);
        response.Headers.Location.ShouldNotBeNull().OriginalString.ShouldBe(ViewerRoutes.Balance("C00123"));
    }

    [Fact]
    public async Task Lookup_WithBlankCustomerId_AsksForOne()
    {
        var response = await _browser.GetAsync(ViewerRoutes.Lookup(" "));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await response.Content.ReadAsStringAsync()).ShouldContain("Enter a customer id.");
    }

    [Fact]
    public async Task Balance_ShowsTheApisBalanceAndRecentAdjustmentsNewestFirst()
    {
        var customerId = TestData.UniqueCustomerId();
        var oldest = TestData.Adjustment(customerId, 300.00m) with { OccurredAt = TestData.OccurredAt.AddDays(-2) };
        var middle = TestData.Adjustment(customerId, -24.50m) with { OccurredAt = TestData.OccurredAt.AddDays(-1) };
        var newest = TestData.Adjustment(customerId, 1000.25m) with { OccurredAt = TestData.OccurredAt };
        foreach (var adjustment in new[] { middle, newest, oldest })
        {
            (await _api.PostAsJsonAsync(LedgerApiRoutes.Adjustments, adjustment)).StatusCode.ShouldBe(HttpStatusCode.Created);
        }

        var response = await _browser.GetAsync(ViewerRoutes.Balance(customerId));

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var page = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
        page.ShouldContain("1,275.75");
        page.ShouldContain("+1,000.25");
        page.ShouldContain("-24.50");
        var positions = new[] { newest, middle, oldest }
            .Select(adjustment => page.IndexOf(adjustment.ExternalAdjustmentId!, StringComparison.Ordinal))
            .ToArray();
        positions.ShouldAllBe(position => position >= 0);
        positions.ShouldBeInOrder();
    }

    [Fact]
    public async Task Balance_ForCustomerWithoutHistory_ShowsZeroAndNoAdjustments()
    {
        var response = await _browser.GetAsync(ViewerRoutes.Balance(TestData.UniqueCustomerId()));

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
        var page = await response.Content.ReadAsStringAsync();
        page.ShouldContain("0.00");
        page.ShouldContain("No adjustments have been recorded for this customer.");
    }

    [Fact]
    public async Task Balance_WithCustomerIdTheApiRejects_ShowsTheApisMessage()
    {
        var response = await _browser.GetAsync(ViewerRoutes.Balance(new string('x', 51)));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await response.Content.ReadAsStringAsync()).ShouldContain("A customer id can be at most 50 characters.");
    }

    public void Dispose()
    {
        _browser.Dispose();
        _api.Dispose();
        _viewer.Dispose();
    }
}
