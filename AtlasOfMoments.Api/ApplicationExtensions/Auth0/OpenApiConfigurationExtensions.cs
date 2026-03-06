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

    // private static void ConfigureApiInfo(OpenApiDocument document, IConfiguration configuration)
    // {
    //     var apiConfig = configuration.GetSection("Api");
    //     document.Info.Version = apiConfig["Version"] ?? "1.0";
    //     document.Info.Title = apiConfig["Title"] ?? "Atlas of Moments API";
    //     document.Info.Description = apiConfig["Description"] ?? "API for managing moments in the Atlas of Moments application.";
    //
    //     var contactName = apiConfig.GetSection("Contact")["Name"];
    //     if (!string.IsNullOrEmpty(contactName))
    //     {
    //         document.Info.Contact = new OpenApiContact { Name = contactName };
    //     }
    // }
}
