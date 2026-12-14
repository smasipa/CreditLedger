# Solution notes

How to run everything is in the [README](README.md).

## Structure

| Project | Purpose |
|---|---|
| `CreditLedger.Domain` | Ledger rules: `Money`, `Adjustment`, `CustomerBalance`, ID types |
| `CreditLedger.Application` | One handler per use case, with validators |
| `CreditLedger.Infrastructure` | EF Core, repository, migrations, health checks |
| `CreditLedger.Contracts` | Request and response types |
| `CreditLedger.Api` | Web API |
| `CreditLedger.MigrationService` | Applies migrations |
| `CreditLedger.Web` | Ops viewer |

Validation runs before every handler, so all field errors come back in one 400. Errors map to 400, 404, 409 or 422 and use the Problem Details format with an `errorCodes` list. Migrations run as a separate step rather than at API startup, and `/health/ready` reports whether the database is reachable and migrated. The integration tests use a real SQL Server in Docker, because unique indexes and concurrency can't be tested reliably in memory.

## What caused the duplicates

The old code looked up the `externalAdjustmentId` and inserted a row if it wasn't found. The column had no unique index. When the same request arrived twice within milliseconds, both requests did the lookup before either inserted, so both inserted. That's why both calls for `adj-2026-0042` in the ops log returned `200 OK`.

## The fix

I added a unique index on `ExternalAdjustmentId`. `AdjustmentRepository.AddOrGetExistingAsync` attempts the insert, and if SQL Server rejects it as a duplicate key, it returns the row that was stored first. If that row has the same customer and amount, the request is a retry and gets the original back with a 200. If not, it's rejected with a 409.

This holds under concurrency because SQL Server checks uniqueness as part of the insert itself, so only one of any number of simultaneous inserts can succeed. It also works across multiple API instances, which an application-level lock wouldn't.

`DuplicateSubmissionTests` sends 20 identical requests at the same moment, five times, and checks that exactly one row is stored. The history shows it failing before the fix:

| Commit | Concurrency test |
|---|---|
| `5a80210` Reproduce duplicate race | Fails: 2 rows stored |
| `670a839` Add unique index | Fails: the losing request gets a 500 |
| `bfe2959` Handle duplicate key race | Passes |

## Existing duplicates

The unique index can't be created while duplicates exist, so the migration that adds it handles them first. I assumed:

- rows sharing an `externalAdjustmentId` are duplicates, since the ID must be unique;
- the earliest row (by `RecordedAt`) is the genuine one;
- nothing should be deleted, so the audit trail survives.

The migration adds an `IsDuplicate` column, flags every copy after the earliest, and creates the unique index only over unflagged rows. Flagged rows stay in the table but are excluded from all queries and balances.

Two things Finance Ops should know. Affected balances will drop when the migration runs. And a flagged copy with a different amount or customer may be a genuine adjustment with a reused ID, so those need a manual check:

```sql
SELECT flagged.*
FROM Adjustments AS flagged
JOIN Adjustments AS kept
  ON kept.ExternalAdjustmentId = flagged.ExternalAdjustmentId AND kept.IsDuplicate = 0
WHERE flagged.IsDuplicate = 1
  AND (flagged.CustomerId <> kept.CustomerId OR flagged.Amount <> kept.Amount);
```

## Other decisions

- Amounts with more than two decimal places are rejected, not rounded.
- Timestamps must include a time zone, and are stored and returned in UTC. Adjustments after `asOf` aren't counted.
- IDs are case-insensitive, matching SQL Server's default collation.

## Running on .NET Framework 4.8

ASP.NET Core and EF Core don't run on .NET Framework, so the hosts and the data access would have to be rewritten. The core logic could mostly be kept.

- **Domain, Application and Contracts:** retarget to .NET Standard 2.0 so they can be shared. That needs the `Microsoft.Bcl.TimeProvider` package for `TimeProvider`, a replacement for `Guid.CreateVersion7` (a .NET 9 API), and a few polyfill types or rewrites for newer C# features such as records and `init`.
- **API:** rewrite on ASP.NET Web API 2, hosted in IIS or OWIN. Problem Details, health checks and dependency injection aren't built in, so they need their own code or a container such as Autofac. Versioning moves to `Asp.Versioning.WebApi`, and the JSON converters for money and UTC times are rewritten for Newtonsoft.Json, Web API's default serializer.
- **Data access:** move from EF Core to EF6 (or Dapper). EF6 has no shadow properties or global query filters, so `IsDuplicate` becomes a normal column that every query filters explicitly, and the filtered unique index is created with raw SQL in the migration. The duplicate-key handling (SQL errors 2601 and 2627) stays the same.
- **Viewer:** rewrite on ASP.NET MVC 5, with Polly for the retries and timeouts.
- **Migrations and configuration:** EF6 migrations, and settings in `Web.config` instead of `appsettings.json`.
- **Tests:** the unit tests mostly carry over. The integration tests would use OWIN's in-memory test server instead of `WebApplicationFactory`.

The duplicate-prevention design wouldn't change, because it depends on SQL Server's unique index, not on the framework.

## What I'd improve next

- Add an automated test for the migration's duplicate flagging, which was only tested manually.
- Calculate the balance with a SQL `SUM` instead of loading every row.

## How AI was used in our project
- Scaffolding our backend
- Writing the integration tests, and unit tests
- Writing some of the class files and verifying how we could port our application to an earlier .NET framework.
- The model used was claude code in VS Code.
