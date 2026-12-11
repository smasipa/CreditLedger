using System.Net;
using System.Net.Http.Json;
using CreditLedger.Contracts.Adjustments;
using CreditLedger.Domain.Adjustments;
using CreditLedger.Infrastructure.Persistence;
using CreditLedger.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace CreditLedger.IntegrationTests.Api;

[Collection(LedgerApiCollection.Name)]
public sealed class DuplicateSubmissionTests(LedgerApiFactory factory)
{
    private const int ConcurrentSubmissions = 20;
    private const int Bursts = 5;

    [Fact]
    public async Task Post_SameAdjustmentConcurrently_PersistsExactlyOnce()
    {
        await WarmUpAsync();

        for (var burst = 0; burst < Bursts; burst++)
        {
            var customerId = TestData.UniqueCustomerId();
            var request = TestData.Adjustment(customerId, 120.00m);

            var responses = await SubmitConcurrentlyAsync(Enumerable.Repeat(request, ConcurrentSubmissions));

            (await CountStoredRowsAsync(request.ExternalAdjustmentId)).ShouldBe(1);
            responses.ShouldAllBe(response => response.StatusCode == HttpStatusCode.Created || response.StatusCode == HttpStatusCode.OK);
            responses.Count(response => response.StatusCode == HttpStatusCode.Created).ShouldBe(1);
            (await BalanceApiTests.GetBalanceAsync(factory.CreateClient(), customerId)).Balance.ShouldBe(120.00m);
        }
    }

    [Fact]
    public async Task Post_DifferentAdjustmentsConcurrently_PersistsEveryOne()
    {
        var customerId = TestData.UniqueCustomerId();
        var requests = Enumerable.Range(1, ConcurrentSubmissions)
            .Select(_ => TestData.Adjustment(customerId, 10.00m))
            .ToArray();

        var responses = await SubmitConcurrentlyAsync(requests);

        responses.ShouldAllBe(response => response.StatusCode == HttpStatusCode.Created);
        (await BalanceApiTests.GetBalanceAsync(factory.CreateClient(), customerId)).Balance.ShouldBe(200.00m);
    }

    private async Task WarmUpAsync()
    {
        var response = await factory.CreateClient().PostAsJsonAsync(
            LedgerApiRoutes.Adjustments,
            TestData.Adjustment(TestData.UniqueCustomerId(), 1.00m));

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
    }

    private async Task<HttpResponseMessage[]> SubmitConcurrentlyAsync(IEnumerable<RecordAdjustmentRequest> requests)
    {
        var startSignal = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        var submissions = requests
            .Select(async request =>
            {
                var client = factory.CreateClient();
                await startSignal.Task;
                return await client.PostAsJsonAsync(LedgerApiRoutes.Adjustments, request);
            })
            .ToArray();

        startSignal.SetResult();

        return await Task.WhenAll(submissions);
    }

    private async Task<int> CountStoredRowsAsync(string? externalAdjustmentId)
    {
        var id = ExternalAdjustmentId.Create(externalAdjustmentId).Value;

        await using var scope = factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<LedgerDbContext>();

        return await dbContext.Adjustments
            .IgnoreQueryFilters()
            .CountAsync(adjustment => adjustment.ExternalAdjustmentId == id);
    }
}
