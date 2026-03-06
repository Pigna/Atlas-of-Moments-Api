using System.Diagnostics.CodeAnalysis;
using AtlasOfMoments.Core.Media;
using AtlasOfMoments.Core.Services;
using AtlasOfMoments.Core.Users;
using AtlasOfMoments.Database.ApplicationExtensions;
using AtlasOfMoments.Database.Context;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Sieve.Models;
using Sieve.Services;

namespace AtlasOfMoments.Core.ApplicationExtensions;

[ExcludeFromCodeCoverage]
public static class ServiceCollectionExtensions
{
    public static void AddCoreServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMediator(options => options.ServiceLifetime = ServiceLifetime.Transient);

        // Register FluentValidation validators from the Core assembly
        services.AddValidatorsFromAssemblyContaining<PostUserRequest>();

        // Configure media upload options
        services.AddSingleton(Options.Create(new MediaUploadOptions()));

        // Configure Sieve for filtering and pagination
        services.Configure<SieveOptions>(options =>
        {
            options.DefaultPageSize = 20;
            options.MaxPageSize = 100;
        });
        services.AddScoped<ISieveProcessor, ApplicationSieveProcessor>();

        // Register services
        services.AddScoped<IActorService, ActorService>();
        services.AddScoped<ITagService, TagService>();

        services.AddDependencies(configuration);
    }

    private static void AddDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDatabaseServices(configuration.GetConnectionString(nameof(MomentDbContext))!);
    }
}
