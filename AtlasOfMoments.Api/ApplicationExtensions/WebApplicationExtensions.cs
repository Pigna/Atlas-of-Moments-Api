using System.Diagnostics.CodeAnalysis;

namespace AtlasOfMoments.Api.ApplicationExtensions;

[ExcludeFromCodeCoverage]
internal static class WebApplicationExtensions
{
    public static void UseApiWebApplication(this WebApplication app)
    {
        // app.UseTelemetry();
        // app.UseRfcResults();
        // app.UseScalar();
        
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapOpenApi();
        app.MapControllers();

        app.MapHealthChecks("/health").AllowAnonymous();
    }
}