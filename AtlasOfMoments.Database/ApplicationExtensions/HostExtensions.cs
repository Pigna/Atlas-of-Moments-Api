using System;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AtlasOfMoments.Database.ApplicationExtensions;

public static class HostExtensions
{
    public static void MigrateDatabase(this IHost host)
    {
        ArgumentNullException.ThrowIfNull(host);

        using var scope = host.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<MomentDbContext>().Database.Migrate();
    }

    public static async Task SeedDatabaseAsync(this IHost host)
    {
        ArgumentNullException.ThrowIfNull(host);

        using var scope = host.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MomentDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<DatabaseSeeder>>();

        var seeder = new DatabaseSeeder(context, logger);
        await seeder.SeedAsync();
    }
}
