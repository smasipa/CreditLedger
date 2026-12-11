using CreditLedger.Infrastructure;
using CreditLedger.Infrastructure.Persistence;
using CreditLedger.IntegrationTests.Infrastructure;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace CreditLedger.IntegrationTests.Persistence;

[Collection(LedgerApiCollection.Name)]
public sealed class DatabaseMigrationTests(LedgerApiFactory factory) : IAsyncLifetime
{
    private readonly ServiceProvider _services = new ServiceCollection()
        .AddLogging()
        .AddInfrastructure(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [DependencyInjection.ConnectionStringConfigurationKey] = new SqlConnectionStringBuilder(factory.DatabaseConnectionString)
                {
                    InitialCatalog = $"FreshLedger_{Guid.NewGuid():N}",
                }.ConnectionString,
            })
            .Build())
        .BuildServiceProvider();

    public Task InitializeAsync() => Task.CompletedTask;

    [Fact]
    public async Task MigrateLedgerDatabase_OnAnEmptyServer_AppliesEveryMigrationOnceInOrder()
    {
        var firstRun = await _services.MigrateLedgerDatabaseAsync();
        var secondRun = await _services.MigrateLedgerDatabaseAsync();

        firstRun.ShouldBe(await ReadEveryMigrationAsync());
        secondRun.ShouldBeEmpty();
    }

    public async Task DisposeAsync()
    {
        await using (var scope = _services.CreateAsyncScope())
        {
            await scope.ServiceProvider.GetRequiredService<LedgerDbContext>().Database.EnsureDeletedAsync();
        }

        await _services.DisposeAsync();
    }

    private async Task<string[]> ReadEveryMigrationAsync()
    {
        await using var scope = _services.CreateAsyncScope();
        return scope.ServiceProvider.GetRequiredService<LedgerDbContext>().Database.GetMigrations().ToArray();
    }
}
