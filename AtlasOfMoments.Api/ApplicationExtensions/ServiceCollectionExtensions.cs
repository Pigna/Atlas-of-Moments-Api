using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AtlasOfMoments.Api.ApplicationExtensions.Auth0;
using AtlasOfMoments.Core.ApplicationExtensions;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Scalar.AspNetCore;

namespace AtlasOfMoments.Api.ApplicationExtensions;

[ExcludeFromCodeCoverage]
internal static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds all API-related services including authentication, OpenAPI documentation, and controllers.
    /// </summary>
    public static void AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure JSON serialization
        services.Configure<JsonOptions>(options =>
        {
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
            options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        });

        services.AddHttpContextAccessor();

        // Required for OpenAPI generation
        services.AddEndpointsApiExplorer();

        // Add Auth0 JWT Bearer authentication
        services.AddAuth0();

        // Add MVC controllers with JSON configuration
        services.AddControllers()
            .AddControllersAsServices()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            });

        // Add Health check
        // Add core services and dependencies
        services.AddDependencies(configuration);
    }

    private static void AddDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddCoreServices(configuration);
    }

    private static void AddAuth0(this IServiceCollection services)
    {
        services.AddOpenApi(options => options.AddCustomOpenApiTransformer());
        services.AddAuth0JwtBearer();
        services.AddScalarAuth0();
        // Permission based services
        // Meta user meta data accessors
    }

    private static void AddScalarAuth0(this IServiceCollection services)
    {
        services.AddSingleton<IConfigureOptions<ScalarOptions>> (provider =>
            new ScalarAuth0Configuration(provider.GetRequiredService<IOptionsMonitor<Auth0ApplicationOptions>>()));
    }
}
