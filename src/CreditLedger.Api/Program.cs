using CreditLedger.Api.Health;
using CreditLedger.Api.OpenApi;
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

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(ApiDocumentation.RoutePattern).WithDocumentPerVersion();
    app.UseSwaggerUI(options =>
    {
        foreach (var description in app.DescribeApiVersions())
        {
            options.SwaggerEndpoint(
                ApiDocumentation.DocumentUrl(description.GroupName),
                $"{ApiDocumentation.Title} {description.GroupName}");
        }

        options.DocumentTitle = ApiDocumentation.Title;
    });
}

app.UseHttpsRedirection();
app.MapControllers();
app.MapLedgerHealthChecks();

await app.RunAsync();
