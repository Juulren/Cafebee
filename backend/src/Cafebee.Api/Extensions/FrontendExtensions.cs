using Microsoft.Extensions.FileProviders;

namespace Cafebee.Api.Extensions;

public static class FrontendExtensions
{
    /// <summary>
    /// Serves the static frontend folder configured in "Frontend:Path" (relative to the project folder).
    /// If the folder doesn't exist, the API still runs on its own.
    /// </summary>
    public static WebApplication UseCafebeeFrontend(this WebApplication app)
    {
        var configured = app.Configuration["Frontend:Path"] ?? "../../../frontend";
        var path = Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, configured));

        if (!Directory.Exists(path))
        {
            app.Logger.LogWarning("Frontend folder not found at {Path}. Only the API will be served.", path);
            return app;
        }

        var files = new PhysicalFileProvider(path);
        app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = files });
        app.UseStaticFiles(new StaticFileOptions { FileProvider = files });
        app.Logger.LogInformation("Serving the website from {Path}", path);
        return app;
    }
}
