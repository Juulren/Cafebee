using Cafebee.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCafebeeDatabase(builder.Configuration, builder.Environment);
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

await app.InitializeDatabaseAsync();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();
app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));

app.Run();

// Exposed so integration tests can reference the entry point.
public partial class Program;
