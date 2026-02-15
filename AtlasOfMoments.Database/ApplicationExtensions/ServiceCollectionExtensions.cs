using System.Diagnostics.CodeAnalysis;
using AtlasOfMoments.Database.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace AtlasOfMoments.Database.ApplicationExtensions;

[ExcludeFromCodeCoverage]
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDatabaseServices(this IServiceCollection services, string connectionString)
    {
        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        var datasource = dataSourceBuilder.Build();
        services.AddDbContext<MomentDbContext>(options => options.UseNpgsql(datasource));

        return services;
    }
}
