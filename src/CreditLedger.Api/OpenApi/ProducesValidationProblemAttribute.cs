using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;

namespace CreditLedger.Api.OpenApi;

internal sealed class ProducesValidationProblemAttribute()
    : ProducesResponseTypeAttribute(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, MediaTypeNames.Application.ProblemJson);
