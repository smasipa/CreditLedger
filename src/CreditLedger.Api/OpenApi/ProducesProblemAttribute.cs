using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;

namespace CreditLedger.Api.OpenApi;

internal sealed class ProducesProblemAttribute(int statusCode)
    : ProducesResponseTypeAttribute(typeof(ProblemDetails), statusCode, MediaTypeNames.Application.ProblemJson);
