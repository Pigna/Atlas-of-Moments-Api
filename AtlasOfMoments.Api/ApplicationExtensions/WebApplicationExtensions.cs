using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading.Tasks;
using AtlasOfMoments.Database.ApplicationExtensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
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

        // Only expose OpenAPI/Scalar in development for security
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseScalar();
        }

        app.MapControllers();
        // app.MapHealthChecks("/health").AllowAnonymous();
    }

    private static void UseScalar(this WebApplication app, Action<ScalarOptions>? configureOptions = null)
    {
        app.MapScalarApiReference(options =>
        {
            options.WithTitle("Atlas of Moments API");
            options.WithTheme(ScalarTheme.Purple);
            options.WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
            options.PersistentAuthentication = true;

            configureOptions?.Invoke(options);
        });
    }
}
