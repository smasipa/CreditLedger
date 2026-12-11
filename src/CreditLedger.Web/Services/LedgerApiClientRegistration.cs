using CreditLedger.Contracts.Versioning;
using CreditLedger.Web.Configuration;
using Microsoft.Extensions.Options;

namespace CreditLedger.Web.Services;

internal static class LedgerApiClientRegistration
{
    private const char PathSeparator = '/';

    public static IServiceCollection AddLedgerApiClient(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<LedgerApiOptions>()
            .Bind(configuration.GetSection(LedgerApiOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services
            .AddHttpClient<ILedgerApiClient, LedgerApiClient>((provider, client) =>
            {
                client.BaseAddress = ToBaseAddress(provider.GetRequiredService<IOptions<LedgerApiOptions>>().Value.BaseUrl);
                client.DefaultRequestHeaders.Add(LedgerApiVersions.HeaderName, LedgerApiVersions.V1);
            })
            .AddStandardResilienceHandler(configuration.GetSection(LedgerApiOptions.ResilienceSectionName));

        return services;
    }

    private static Uri ToBaseAddress(string baseUrl) =>
        new(baseUrl.EndsWith(PathSeparator) ? baseUrl : baseUrl + PathSeparator);
}
