using CreditLedger.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CreditLedger.IntegrationTests.Infrastructure;

public sealed class UnmigratedDatabaseApiFactory(string connectionString) : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.UseSetting(DependencyInjection.ConnectionStringConfigurationKey, connectionString);
}
