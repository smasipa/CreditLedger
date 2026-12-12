using System.Net;
using CreditLedger.IntegrationTests.Infrastructure;
using Microsoft.Data.SqlClient;
using Shouldly;

namespace CreditLedger.IntegrationTests.Api;

[Collection(LedgerApiCollection.Name)]
public sealed class UnmigratedDatabaseHealthTests(LedgerApiFactory ledgerApi) : IAsyncLifetime
{
    private readonly string _databaseName = $"Unmigrated_{Guid.NewGuid():N}";
    private UnmigratedDatabaseApiFactory? _factory;

    public async Task InitializeAsync()
    {
        await ExecuteOnServerAsync($"CREATE DATABASE [{_databaseName}]");

        _factory = new UnmigratedDatabaseApiFactory(new SqlConnectionStringBuilder(ledgerApi.DatabaseConnectionString)
        {
            InitialCatalog = _databaseName,
        }.ConnectionString);
    }

    [Fact]
    public async Task Ready_WithDatabaseReachableButNotMigrated_ReportsServiceUnavailable()
    {
        using var client = _factory.ShouldNotBeNull().CreateClient();

        var response = await client.GetAsync(LedgerApiRoutes.ReadyHealth);

        response.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
    }

    [Fact]
    public async Task Live_WithDatabaseNotMigrated_StillReportsHealthy()
    {
        using var client = _factory.ShouldNotBeNull().CreateClient();

        var response = await client.GetAsync(LedgerApiRoutes.LiveHealth);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    public async Task DisposeAsync()
    {
        if (_factory is not null)
        {
            await _factory.DisposeAsync();
        }

        SqlConnection.ClearAllPools();
        await ExecuteOnServerAsync($"ALTER DATABASE [{_databaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{_databaseName}]");
    }

    private async Task ExecuteOnServerAsync(string sql)
    {
        await using var connection = new SqlConnection(ledgerApi.DatabaseConnectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }
}
