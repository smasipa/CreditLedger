using CreditLedger.Api.Health;
using CreditLedger.Api.Versioning;
using CreditLedger.Application;
using CreditLedger.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();

builder.Services.AddLedgerApiVersioning();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseHttpsRedirection();
app.MapControllers();
app.MapLedgerHealthChecks();

await app.RunAsync();
