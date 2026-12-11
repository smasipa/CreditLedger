extern alias Viewer;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace CreditLedger.IntegrationTests.Infrastructure;

public sealed class LedgerViewerFactory(Func<HttpMessageHandler> createLedgerApiHandler)
    : WebApplicationFactory<Viewer::Program>
{
    private const string LedgerApiBaseUrlKey = "LedgerApi:BaseUrl";
    private const string LedgerApiBaseUrl = "http://ledger-api.test/";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting(LedgerApiBaseUrlKey, LedgerApiBaseUrl);
        builder.ConfigureTestServices(services =>
            services.ConfigureHttpClientDefaults(client => client.ConfigurePrimaryHttpMessageHandler(createLedgerApiHandler)));
    }
}
