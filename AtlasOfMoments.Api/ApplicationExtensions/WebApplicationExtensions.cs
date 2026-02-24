using System.Diagnostics.CodeAnalysis;
using AtlasOfMoments.Database.ApplicationExtensions;
using Microsoft.AspNetCore.Builder;
using Scalar.AspNetCore;

namespace AtlasOfMoments.Api.ApplicationExtensions;

[ExcludeFromCodeCoverage]
internal static class WebApplicationExtensions
{
    public static void UseApiWebApplication(this WebApplication app)
    {
        // app.UseTelemetry();
        // app.UseRfcResults();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MigrateDatabase();

        //TODO: Add check for environment and only use in development
        app.MapOpenApi();
        app.MapControllers();

        app.MapScalarApiReference();
        // app.MapHealthChecks("/health").AllowAnonymous();
    }
}
