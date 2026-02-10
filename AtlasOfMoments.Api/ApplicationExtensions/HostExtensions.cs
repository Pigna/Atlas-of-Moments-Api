using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Hosting;

namespace AtlasOfMoments.Api.ApplicationExtensions;

[ExcludeFromCodeCoverage]
internal static class HostExtensions
{
    public static void ConfigureApiHost(this IHostBuilder host)
    {
        host.ConfigureHostOptions(options => options.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore);
        host.UseDefaultServiceProvider(options =>
        {
            options.ValidateScopes = true;
            options.ValidateOnBuild = true;
        });
    }
}