using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace AtlasOfMoments.Api.ApplicationExtensions;

[ExcludeFromCodeCoverage]
internal static class HostExtensions
{
    public static void ConfigureApiHost(this IHostBuilder host)
    {
        //TODO: Telemetry, Health Checks, etc.
        host.ConfigureHostOptions(options => options.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore);
        host.UseDefaultServiceProvider(options =>
            {
                options.ValidateScopes = true;
                options.ValidateOnBuild = true;
            }
        );

        host.UseSerilog((context, config) =>
            config
                .ReadFrom.Configuration(context.Configuration)
                .Enrich.FromLogContext()
        );
    }
}
