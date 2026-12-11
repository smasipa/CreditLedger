using CreditLedger.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CreditLedger.IntegrationTests.Infrastructure;

public sealed class UnreachableDatabaseApiFactory : WebApplicationFactory<Program>
{
    private const string UnreachableConnectionString =
        "Server=127.0.0.1,1;Database=CreditLedger;User Id=sa;Password=unused;Connect Timeout=2;TrustServerCertificate=True";

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.UseSetting(DependencyInjection.ConnectionStringConfigurationKey, UnreachableConnectionString);
}
