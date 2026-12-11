using Asp.Versioning;
using CreditLedger.Api.Errors;
using CreditLedger.Api.Mapping;
using CreditLedger.Api.OpenApi;
using CreditLedger.Api.Routing;
using CreditLedger.Application.Abstractions.Messaging;
using CreditLedger.Application.Balances.GetBalance;
using CreditLedger.Contracts.Balances;
using CreditLedger.Contracts.Versioning;
using CreditLedger.Domain.Customers;
using Microsoft.AspNetCore.Mvc;

namespace CreditLedger.Api.Controllers;

[ApiController]
[ApiVersion(LedgerApiVersions.V1)]
[Route(ApiRoutes.Customers)]
public sealed class CustomersController(
    IRequestHandler<GetBalanceQuery, CustomerBalance> getBalance) : ControllerBase
{
    [HttpGet(ApiRoutes.CustomerBalance)]
    [ProducesResponseType<BalanceResponse>(StatusCodes.Status200OK)]
    [ProducesValidationProblem]
    public async Task<IActionResult> GetBalance(string customerId, CancellationToken cancellationToken)
    {
        var result = await getBalance.HandleAsync(new GetBalanceQuery(customerId), cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value.ToResponse())
            : this.ToProblemResult(result.Errors);
    }
}
