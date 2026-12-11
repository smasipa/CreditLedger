using System.Net.Mime;
using Asp.Versioning;
using CreditLedger.Api.Errors;
using CreditLedger.Api.Mapping;
using CreditLedger.Api.OpenApi;
using CreditLedger.Api.Routing;
using CreditLedger.Application.Abstractions.Messaging;
using CreditLedger.Application.Adjustments.GetAdjustment;
using CreditLedger.Application.Adjustments.RecordAdjustment;
using CreditLedger.Contracts.Adjustments;
using CreditLedger.Contracts.Versioning;
using CreditLedger.Domain.Adjustments;
using Microsoft.AspNetCore.Mvc;

namespace CreditLedger.Api.Controllers;

[ApiController]
[ApiVersion(LedgerApiVersions.V1)]
[Route(ApiRoutes.Adjustments)]
public sealed class AdjustmentsController(
    IRequestHandler<RecordAdjustmentCommand, RecordAdjustmentOutcome> recordAdjustment,
    IRequestHandler<GetAdjustmentQuery, Adjustment> getAdjustment) : ControllerBase
{
    [HttpPost]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType<AdjustmentResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<AdjustmentResponse>(StatusCodes.Status200OK)]
    [ProducesValidationProblem]
    [ProducesProblem(StatusCodes.Status409Conflict)]
    [ProducesProblem(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Record(RecordAdjustmentRequest request, CancellationToken cancellationToken)
    {
        var result = await recordAdjustment.HandleAsync(request.ToCommand(), cancellationToken);
        if (!result.IsSuccess)
        {
            return this.ToProblemResult(result.Errors);
        }

        var adjustment = result.Value.Adjustment.ToResponse();

        if (result.Value.IsNewlyRecorded)
        {
            return CreatedAtAction(nameof(GetByExternalId), new { adjustment.ExternalAdjustmentId }, adjustment);
        }

        return Ok(adjustment);
    }

    [HttpGet(ApiRoutes.ByExternalAdjustmentId)]
    [ProducesResponseType<AdjustmentResponse>(StatusCodes.Status200OK)]
    [ProducesValidationProblem]
    [ProducesProblem(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByExternalId(string externalAdjustmentId, CancellationToken cancellationToken)
    {
        var result = await getAdjustment.HandleAsync(new GetAdjustmentQuery(externalAdjustmentId), cancellationToken);

        return result.IsSuccess
            ? Ok(result.Value.ToResponse())
            : this.ToProblemResult(result.Errors);
    }
}
