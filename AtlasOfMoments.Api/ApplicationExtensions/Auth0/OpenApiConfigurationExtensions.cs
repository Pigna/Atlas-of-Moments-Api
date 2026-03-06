using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace AtlasOfMoments.Api.ApplicationExtensions.Auth0;

/// <summary>
/// Extension methods for configuring OpenAPI documentation.
/// </summary>
[ExcludeFromCodeCoverage]
internal static class OpenApiConfigurationExtensions
{
    public static void AddAuth0JwtBearer(this IServiceCollection services)
    {
        services.AddOptions<Auth0ApplicationOptions>().BindConfiguration(nameof(Auth0ApplicationOptions));
        services.AddTransient<IPostConfigureOptions<JwtBearerOptions>, JwtBearerOptionsConfiguration>();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddAuthorization();
    }
}
