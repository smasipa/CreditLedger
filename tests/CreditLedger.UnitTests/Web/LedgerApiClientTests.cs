using System.Net;
using System.Net.Mime;
using System.Text;
using CreditLedger.Web.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;

namespace CreditLedger.UnitTests.Web;

public sealed class LedgerApiClientTests
{
    private static readonly Uri BaseAddress = new("http://ledger.test/");

    [Fact]
    public async Task GetBalanceAsync_WhenApiAnswers_ReturnsTheBalanceFromAnEscapedPath()
    {
        var handler = RespondingWith(HttpStatusCode.OK, """{"customerId":"C 001/x","balance":12.50,"asOf":"2026-12-11T08:00:00Z"}""");

        var result = await CreateClient(handler).GetBalanceAsync("C 001/x", CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Balance.ShouldBe(12.50m);
        result.Value.AsOf.ShouldBe(new DateTimeOffset(2026, 12, 11, 8, 0, 0, TimeSpan.Zero));
        handler.RequestedUris.ShouldHaveSingleItem().ShouldNotBeNull().PathAndQuery.ShouldBe("/ledger/customers/C%20001%2Fx/balance");
    }

    [Fact]
    public async Task GetRecentAdjustmentsAsync_SendsTheLimitAndReadsTheList()
    {
        var handler = RespondingWith(
            HttpStatusCode.OK,
            """[{"externalAdjustmentId":"adj-1","customerId":"C00123","amount":-20.50,"reason":"Fee","notes":null,"occurredAt":"2026-12-10T09:00:00Z","recordedAt":"2026-12-10T09:00:01Z"}]""");

        var result = await CreateClient(handler).GetRecentAdjustmentsAsync("C00123", 5, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldHaveSingleItem().Amount.ShouldBe(-20.50m);
        handler.RequestedUris.ShouldHaveSingleItem().ShouldNotBeNull().PathAndQuery.ShouldBe("/ledger/customers/C00123/adjustments?limit=5");
    }

    [Fact]
    public async Task GetBalanceAsync_WhenApiRejectsTheRequest_ReturnsItsFieldMessages()
    {
        var handler = RespondingWith(
            HttpStatusCode.BadRequest,
            """{"title":"One or more validation errors occurred.","status":400,"errors":{"customerId":["A customer id can be at most 50 characters."]}}""",
            MediaTypeNames.Application.ProblemJson);

        var result = await CreateClient(handler).GetBalanceAsync(new string('x', 51), CancellationToken.None);

        result.Failure.ShouldBe(LedgerApiFailure.Rejected);
        result.Messages.ShouldBe(["A customer id can be at most 50 characters."]);
    }

    [Fact]
    public async Task GetBalanceAsync_WhenApiRejectsWithoutFieldErrors_ReturnsTheDetail()
    {
        var handler = RespondingWith(
            HttpStatusCode.BadRequest,
            """{"title":"Bad request","status":400,"detail":"The requested API version is not supported."}""",
            MediaTypeNames.Application.ProblemJson);

        var result = await CreateClient(handler).GetBalanceAsync("C00123", CancellationToken.None);

        result.Messages.ShouldBe(["The requested API version is not supported."]);
    }

    [Fact]
    public async Task GetBalanceAsync_WhenApiFails_ReturnsUnavailable()
    {
        var handler = RespondingWith(HttpStatusCode.InternalServerError, "{}");

        var result = await CreateClient(handler).GetBalanceAsync("C00123", CancellationToken.None);

        result.IsSuccess.ShouldBeFalse();
        result.Failure.ShouldBe(LedgerApiFailure.Unavailable);
        result.Messages.ShouldHaveSingleItem().ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task GetBalanceAsync_WhenApiCannotBeReached_ReturnsUnavailable()
    {
        var handler = new StubHttpMessageHandler(_ => throw new HttpRequestException("Connection refused"));

        var result = await CreateClient(handler).GetBalanceAsync("C00123", CancellationToken.None);

        result.Failure.ShouldBe(LedgerApiFailure.Unavailable);
    }

    [Fact]
    public async Task GetBalanceAsync_WhenApiSendsSomethingOtherThanJson_ReturnsUnavailable()
    {
        var handler = RespondingWith(HttpStatusCode.OK, "<html>proxy error</html>", MediaTypeNames.Text.Html);

        var result = await CreateClient(handler).GetBalanceAsync("C00123", CancellationToken.None);

        result.Failure.ShouldBe(LedgerApiFailure.Unavailable);
    }

    private static LedgerApiClient CreateClient(StubHttpMessageHandler handler) =>
        new(new HttpClient(handler) { BaseAddress = BaseAddress }, NullLogger<LedgerApiClient>.Instance);

    private static StubHttpMessageHandler RespondingWith(
        HttpStatusCode statusCode,
        string body,
        string mediaType = MediaTypeNames.Application.Json) =>
        new(_ => new HttpResponseMessage(statusCode) { Content = new StringContent(body, Encoding.UTF8, mediaType) });
}
