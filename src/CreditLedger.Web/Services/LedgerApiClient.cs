using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CreditLedger.Contracts.Adjustments;
using CreditLedger.Contracts.Balances;
using CreditLedger.Web.Logging;
using CreditLedger.Web.Models;
using Polly;

namespace CreditLedger.Web.Services;

internal sealed class LedgerApiClient(HttpClient httpClient, ILogger<LedgerApiClient> logger) : ILedgerApiClient
{
    public Task<LedgerApiResult<BalanceResponse>> GetBalanceAsync(string customerId, CancellationToken cancellationToken) =>
        GetAsync<BalanceResponse>(LedgerApiPaths.CustomerBalance(customerId), cancellationToken);

    public Task<LedgerApiResult<IReadOnlyList<AdjustmentResponse>>> GetRecentAdjustmentsAsync(
        string customerId,
        int limit,
        CancellationToken cancellationToken) =>
        GetAsync<IReadOnlyList<AdjustmentResponse>>(LedgerApiPaths.RecentAdjustments(customerId, limit), cancellationToken);

    private async Task<LedgerApiResult<T>> GetAsync<T>(string path, CancellationToken cancellationToken)
        where T : class
    {
        try
        {
            using var response = await httpClient.GetAsync(path, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var value = await response.Content.ReadFromJsonAsync<T>(cancellationToken);
                if (value is not null)
                {
                    return LedgerApiResult<T>.Success(value);
                }
            }
            else if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                return LedgerApiResult<T>.Rejected(await ReadProblemMessagesAsync(response, cancellationToken));
            }

            logger.LedgerApiReturnedUnexpectedResponse(path, (int)response.StatusCode);
            return LedgerApiResult<T>.Unavailable();
        }
        catch (HttpRequestException exception)
        {
            return CallFailed<T>(path, exception);
        }
        catch (ExecutionRejectedException exception)
        {
            return CallFailed<T>(path, exception);
        }
        catch (JsonException exception)
        {
            return CallFailed<T>(path, exception);
        }
        catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            return CallFailed<T>(path, exception);
        }
    }

    private LedgerApiResult<T> CallFailed<T>(string path, Exception exception)
        where T : class
    {
        logger.LedgerApiCallFailed(exception, path);
        return LedgerApiResult<T>.Unavailable();
    }

    private static async Task<IReadOnlyList<string>> ReadProblemMessagesAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(cancellationToken);
        if (problem is null)
        {
            return [ViewerMessages.RequestRejected];
        }

        var fieldMessages = problem.Errors.SelectMany(field => field.Value).ToArray();
        if (fieldMessages.Length > 0)
        {
            return fieldMessages;
        }

        return [problem.Detail ?? problem.Title ?? ViewerMessages.RequestRejected];
    }
}
