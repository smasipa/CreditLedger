using System.Net;
using System.Net.Http.Json;
using System.Net.Mime;
using System.Text;
using System.Text.Json;
using CreditLedger.Contracts.Adjustments;
using CreditLedger.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Shouldly;

namespace CreditLedger.IntegrationTests.Api;

[Collection(LedgerApiCollection.Name)]
public sealed class AdjustmentsApiTests(LedgerApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Post_WithValidAdjustment_Returns201WithLocationAndTwoDecimalUtcBody()
    {
        var request = TestData.Adjustment(TestData.UniqueCustomerId(), 50m);

        var response = await _client.PostAsJsonAsync(LedgerApiRoutes.Adjustments, request);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        response.Headers.Location.ShouldNotBeNull().AbsolutePath.ShouldBe(LedgerApiRoutes.Adjustment(request.ExternalAdjustmentId.ShouldNotBeNull()));

        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        body.RootElement.GetProperty("amount").GetRawText().ShouldBe("50.00");
        body.RootElement.GetProperty("occurredAt").GetString().ShouldBe("2026-11-12T10:30:00Z");
    }

    [Fact]
    public async Task Post_RepeatedWithSameExternalId_Returns200WithOriginalAndRecordsOnce()
    {
        var customerId = TestData.UniqueCustomerId();
        var original = TestData.Adjustment(customerId, 120m);
        var retry = original with { Reason = "Manual credit (retry)", OccurredAt = TestData.OccurredAt.AddSeconds(2) };

        var first = await _client.PostAsJsonAsync(LedgerApiRoutes.Adjustments, original);
        var second = await _client.PostAsJsonAsync(LedgerApiRoutes.Adjustments, retry);

        first.StatusCode.ShouldBe(HttpStatusCode.Created);
        second.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await second.Content.ReadFromJsonAsync<AdjustmentResponse>()).ShouldNotBeNull().Reason.ShouldBe(original.Reason);

        var balance = await BalanceApiTests.GetBalanceAsync(_client, customerId);
        balance.Balance.ShouldBe(120.00m);
    }

    [Fact]
    public async Task Post_SameExternalIdWithDifferentAmount_Returns409AndKeepsOriginal()
    {
        var customerId = TestData.UniqueCustomerId();
        var original = TestData.Adjustment(customerId, 120m);

        await _client.PostAsJsonAsync(LedgerApiRoutes.Adjustments, original);
        var conflicting = await _client.PostAsJsonAsync(LedgerApiRoutes.Adjustments, original with { Amount = 1200m });

        conflicting.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await conflicting.ReadErrorCodesAsync()).ShouldBe(["adjustment.external_id_conflict"]);
        (await BalanceApiTests.GetBalanceAsync(_client, customerId)).Balance.ShouldBe(120.00m);
    }

    [Fact]
    public async Task Post_RepeatedWithCustomerIdInDifferentCase_Returns200WithOriginal()
    {
        var customerId = TestData.UniqueCustomerId();
        var original = TestData.Adjustment(customerId, 120m);

        var first = await _client.PostAsJsonAsync(LedgerApiRoutes.Adjustments, original);
        var retry = await _client.PostAsJsonAsync(LedgerApiRoutes.Adjustments, original with { CustomerId = customerId.ToUpperInvariant() });

        first.StatusCode.ShouldBe(HttpStatusCode.Created);
        retry.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await BalanceApiTests.GetBalanceAsync(_client, customerId)).Balance.ShouldBe(120.00m);
    }

    [Fact]
    public async Task Post_WithMissingAndInvalidFields_Returns400WithEveryFieldInOneResponse()
    {
        var request = new RecordAdjustmentRequest { Amount = 10.001m };

        var response = await _client.PostAsJsonAsync(LedgerApiRoutes.Adjustments, request);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        response.Content.Headers.ContentType.ShouldNotBeNull().MediaType.ShouldBe(MediaTypeNames.Application.ProblemJson);
        var problem = (await response.Content.ReadFromJsonAsync<ValidationProblemDetails>()).ShouldNotBeNull();
        problem.Errors.Keys.ShouldBe(
            ["externalAdjustmentId", "customerId", "amount", "reason", "occurredAt"],
            ignoreOrder: true);
    }

    [Fact]
    public async Task Post_WithTimestampWithoutTimeZone_Returns400()
    {
        const string json = """
            {
              "externalAdjustmentId": "adj-no-zone",
              "customerId": "C00123",
              "amount": 10.00,
              "reason": "Return",
              "occurredAt": "2026-11-12T10:30:00"
            }
            """;

        var response = await _client.PostAsync(
            LedgerApiRoutes.Adjustments,
            new StringContent(json, Encoding.UTF8, MediaTypeNames.Application.Json));

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Post_OccurringInTheFuture_Returns422WithErrorCode()
    {
        var request = TestData.Adjustment(TestData.UniqueCustomerId(), 10m) with
        {
            OccurredAt = DateTimeOffset.UtcNow.AddDays(1),
        };

        var response = await _client.PostAsJsonAsync(LedgerApiRoutes.Adjustments, request);

        response.StatusCode.ShouldBe(HttpStatusCode.UnprocessableEntity);
        (await response.ReadErrorCodesAsync()).ShouldBe(["adjustment.occurred_in_the_future"]);
    }

    [Fact]
    public async Task GetByExternalId_ForUnknownAdjustment_Returns404()
    {
        var response = await _client.GetAsync(LedgerApiRoutes.Adjustment(TestData.UniqueExternalAdjustmentId()));

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}
