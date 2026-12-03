using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Cafebee.Tests.Support;

/// <summary>Runs the real API against its own temporary database file, never the developer's cafebee.db.</summary>
public class CafebeeApiFactory : WebApplicationFactory<Program>
{
    public const string AdminKey = "test-admin-key";
    private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"cafebee-tests-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Cafebee", $"Data Source={_databasePath};Pooling=False");
        builder.UseSetting("Admin:ApiKey", AdminKey);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (File.Exists(_databasePath)) File.Delete(_databasePath);
    }
}
