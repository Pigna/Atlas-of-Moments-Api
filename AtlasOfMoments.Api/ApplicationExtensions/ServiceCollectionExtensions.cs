using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AtlasOfMoments.Core.ApplicationExtensions;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AtlasOfMoments.Api.ApplicationExtensions;

[ExcludeFromCodeCoverage]
internal static class ServiceCollectionExtensions
{
    public static void AddApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JsonOptions>(options =>
            {
                options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
                options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            }
        );

        services.AddHttpContextAccessor();

        // TODO: Required for OpenAPI/Swagger generation?
        services.AddEndpointsApiExplorer();

        // services.AddRouteKebaberizer();
        //Fluent validation
        //Telementry
        services.AddOpenApi();
        //Sieve?
        //Custom RFC results?

        //Add custom rfc results to OpenApi

        services.AddControllers()
            .AddControllersAsServices()
            .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                    options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                }
            );

        // Add Health check
        services.AddDependencies(configuration);
    }

    private static void AddDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddCoreServices(configuration);
    }
}
