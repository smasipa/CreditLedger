namespace CreditLedger.IntegrationTests.Infrastructure;

[CollectionDefinition(Name)]
public sealed class LedgerApiCollection : ICollectionFixture<LedgerApiFactory>
{
    public const string Name = "Ledger API with SQL Server";
}
