using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading.Tasks;
using AtlasOfMoments.Database.ApplicationExtensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.FileProviders;
using Scalar.AspNetCore;

namespace AtlasOfMoments.Api.ApplicationExtensions;

[ExcludeFromCodeCoverage]
internal static class WebApplicationExtensions
{
    public static async Task UseApiWebApplicationAsync(this WebApplication app)
    {
        // app.UseTelemetry();
        // app.UseRfcResults();

        app.UseAuthentication();
        app.UseAuthorization();

        // Configure static file serving for uploaded media
        var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
        if (!Directory.Exists(uploadsPath))
        {
            Directory.CreateDirectory(uploadsPath);
        }

        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(uploadsPath),
            RequestPath = "/uploads"
        });

        app.MigrateDatabase();
        await app.SeedDatabaseAsync();

        //TODO: Add check for environment and only use in development
        app.MapOpenApi();

        app.MapScalarApiReference();

        app.MapControllers();
        // app.MapHealthChecks("/health").AllowAnonymous();
    }
}
