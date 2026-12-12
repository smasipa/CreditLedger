# CreditLedger

A small customer credit ledger: a Web API for recording adjustments and reading balances, and an MVC page for looking them up. The design and the duplicate-submission fix are explained in [SOLUTION.md](SOLUTION.md).

## You'll need

- The [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server LocalDB, which comes with Visual Studio. To use a different SQL Server, change `ConnectionStrings:LedgerDb` in `appsettings.Development.json` for both the API and the MigrationService.
- Docker, only for the integration tests

## Running it

Run these from the repository root, each in its own terminal.

Create the database first. The API doesn't migrate it on startup, so without this step every request fails. It's safe to run again:

```powershell
dotnet run --project src/CreditLedger.MigrationService --launch-profile Development
```

Start the API, which opens Swagger at http://localhost:5265/swagger:

```powershell
dotnet run --project src/CreditLedger.Api --launch-profile http
```

Start the viewer, then open http://localhost:5052 and enter a customer ID:

```powershell
dotnet run --project src/CreditLedger.Web --launch-profile http
```

There are sample requests for every endpoint in `src/CreditLedger.Api/CreditLedger.Api.http`.

## Running the tests

```powershell
dotnet test CreditLedger.slnx
```

This runs both suites. The integration tests start SQL Server in Docker, so the first run takes a few minutes while the image downloads. To run only the unit tests, which don't need Docker:

```powershell
dotnet test tests/CreditLedger.UnitTests
```
