using Cafebee.Api.Extensions;
using Cafebee.Api.Localization;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddCafebeeDatabase(builder.Configuration, builder.Environment)
    .AddCafebeeRepositories()
    .AddCafebeeServices(builder.Configuration)
    .AddCafebeeWeb(builder.Configuration);

var app = builder.Build();

await app.InitializeDatabaseAsync();

// The request's language comes from ?lang=es or the Accept-Language header the website sends.
// It runs first so that error responses are translated too.
app.UseRequestLocalization(options =>
{
    options.SetDefaultCulture(Language.Default)
        .AddSupportedCultures(Language.Supported)
        .AddSupportedUICultures(Language.Supported);
    options.ApplyCurrentCultureToResponseHeaders = true; // Content-Language: es
    options.RequestCultureProviders.Insert(0,
        new Microsoft.AspNetCore.Localization.QueryStringRequestCultureProvider { QueryStringKey = "lang", UIQueryStringKey = "lang" });
});

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseCors(ServiceCollectionExtensions.FrontendCorsPolicy);

// Serves the JavaScript frontend (../../../frontend), so one `dotnet run` starts the whole site.
app.UseCafebeeFrontend();

// API documentation: /openapi/v1.json and the interactive reference at /docs
app.MapOpenApi();
app.MapScalarApiReference("/docs", options => options
    .WithTitle("Cafebee API")
    .WithTheme(ScalarTheme.Purple));

app.MapControllers();
app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));

app.Run();

// Exposed so integration tests can reference the entry point.
public partial class Program;
