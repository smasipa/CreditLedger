using System.Net.Mime;
using System.Text.Json;
using CreditLedger.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace CreditLedger.Api.Errors;

internal static class ErrorResults
{
    public const string ErrorCodesExtension = "errorCodes";

    private const string BusinessRuleTitle = "The request breaks a ledger rule.";
    private const string NotFoundTitle = "The resource was not found.";
    private const string ConflictTitle = "The request conflicts with what is already recorded.";

    public static ObjectResult ToProblemResult(this ControllerBase controller, IReadOnlyList<Error> errors)
    {
        var problem = CreateProblemDetailsFor(controller, errors);
        problem.Extensions[ErrorCodesExtension] = errors.Select(error => error.Code).ToArray();

        return new ObjectResult(problem)
        {
            StatusCode = problem.Status,
            ContentTypes = { MediaTypeNames.Application.ProblemJson },
        };
    }

    private static ProblemDetails CreateProblemDetailsFor(ControllerBase controller, IReadOnlyList<Error> errors)
    {
        if (HasKind(errors, ErrorKind.Validation))
        {
            return CreateValidationProblemDetails(controller, errors);
        }

        if (HasKind(errors, ErrorKind.NotFound))
        {
            return CreateProblemDetails(controller, errors, StatusCodes.Status404NotFound, NotFoundTitle);
        }

        if (HasKind(errors, ErrorKind.Conflict))
        {
            return CreateProblemDetails(controller, errors, StatusCodes.Status409Conflict, ConflictTitle);
        }

        return CreateProblemDetails(controller, errors, StatusCodes.Status422UnprocessableEntity, BusinessRuleTitle);
    }

    private static bool HasKind(IReadOnlyList<Error> errors, ErrorKind kind) =>
        errors.Any(error => error.Kind == kind);

    private static ValidationProblemDetails CreateValidationProblemDetails(ControllerBase controller, IReadOnlyList<Error> errors)
    {
        foreach (var error in errors)
        {
            controller.ModelState.AddModelError(ToJsonName(error.Field), error.Message);
        }

        return controller.ProblemDetailsFactory.CreateValidationProblemDetails(controller.HttpContext, controller.ModelState);
    }

    private static ProblemDetails CreateProblemDetails(ControllerBase controller, IReadOnlyList<Error> errors, int statusCode, string title) =>
        controller.ProblemDetailsFactory.CreateProblemDetails(
            controller.HttpContext,
            statusCode,
            title,
            detail: string.Join(" ", errors.Select(error => error.Message)));

    private static string ToJsonName(string? field) =>
        string.IsNullOrEmpty(field) ? string.Empty : JsonNamingPolicy.CamelCase.ConvertName(field);
}
