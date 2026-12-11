using CreditLedger.Web.Configuration;
using CreditLedger.Web.Models;
using CreditLedger.Web.Routing;
using CreditLedger.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace CreditLedger.Web.Controllers;

public sealed class CustomersController(ILedgerApiClient ledgerApi, IOptions<LedgerApiOptions> options) : Controller
{
    [HttpGet(WebRoutes.Home, Name = WebRoutes.HomeName)]
    public IActionResult Index() => View(new CustomerLookupViewModel(CustomerId: null, Problems: []));

    [HttpGet(WebRoutes.CustomerLookup, Name = WebRoutes.CustomerLookupName)]
    public IActionResult Lookup(string? customerId)
    {
        if (string.IsNullOrWhiteSpace(customerId))
        {
            return ShowLookupProblems(customerId, [ViewerMessages.CustomerIdRequired], StatusCodes.Status400BadRequest);
        }

        return RedirectToRoute(WebRoutes.CustomerBalanceName, new { customerId = customerId.Trim() });
    }

    [HttpGet(WebRoutes.CustomerBalance, Name = WebRoutes.CustomerBalanceName)]
    public async Task<IActionResult> Balance(string customerId, CancellationToken cancellationToken)
    {
        var balance = await ledgerApi.GetBalanceAsync(customerId, cancellationToken);
        if (!balance.IsSuccess)
        {
            return ShowLookupProblems(customerId, balance);
        }

        var recentAdjustments = await ledgerApi.GetRecentAdjustmentsAsync(
            customerId,
            options.Value.RecentAdjustmentsToShow,
            cancellationToken);
        if (!recentAdjustments.IsSuccess)
        {
            return ShowLookupProblems(customerId, recentAdjustments);
        }

        return View(new CustomerBalanceViewModel(balance.Value, recentAdjustments.Value));
    }

    private ViewResult ShowLookupProblems<T>(string customerId, LedgerApiResult<T> failedResult)
        where T : class
    {
        var statusCode = failedResult.Failure == LedgerApiFailure.Rejected
            ? StatusCodes.Status400BadRequest
            : StatusCodes.Status502BadGateway;

        return ShowLookupProblems(customerId, failedResult.Messages, statusCode);
    }

    private ViewResult ShowLookupProblems(string? customerId, IReadOnlyList<string> problems, int statusCode)
    {
        var view = View(nameof(Index), new CustomerLookupViewModel(customerId, problems));
        view.StatusCode = statusCode;
        return view;
    }
}
