using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Shouldly;

namespace CreditLedger.IntegrationTests.Infrastructure;

internal static class ProblemResponses
{
    private const string ErrorCodesExtension = "errorCodes";

    public static async Task<string?[]> ReadErrorCodesAsync(this HttpResponseMessage response)
    {
        var problem = (await response.Content.ReadFromJsonAsync<ProblemDetails>()).ShouldNotBeNull();

        return problem.Extensions[ErrorCodesExtension]
            .ShouldBeOfType<JsonElement>()
            .EnumerateArray()
            .Select(code => code.GetString())
            .ToArray();
    }
}
