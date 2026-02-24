using System;
using AtlasOfMoments.Database.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AtlasOfMoments.Database.ApplicationExtensions;

public static class HostExtensions
{

    public static void MigrateDatabase(this IHost host)
    {
        ArgumentNullException.ThrowIfNull(host);

        using var scope = host.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<MomentDbContext>().Database.Migrate();
    }
}
