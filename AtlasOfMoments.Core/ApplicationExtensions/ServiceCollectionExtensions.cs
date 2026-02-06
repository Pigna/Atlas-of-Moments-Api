using System.Diagnostics.CodeAnalysis;
using AtlasOfMoments.Database.ApplicationExtensions;
using AtlasOfMoments.Database.Context;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AtlasOfMoments.Core.ApplicationExtensions;

[ExcludeFromCodeCoverage]
public static class ServiceCollectionExtensions
{
    public static void AddCoreServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMediator(options => options.ServiceLifetime = ServiceLifetime.Transient);
        
        //Validators
        
        AddDependencies(services, configuration);
    }

    private static void AddDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDatabaseServices(configuration.GetConnectionString(nameof(EventDbContext))!);
    }
}