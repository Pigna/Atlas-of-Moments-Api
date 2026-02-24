using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AtlasOfMoments.Database.Context;

/// <summary>
/// Factory for creating MomentDbContext instances at design time for EF Core migrations.
/// </summary>
public class MomentDbContextFactory : IDesignTimeDbContextFactory<MomentDbContext>
{
    public MomentDbContext CreateDbContext(string[] args)
    {
        const string connectionString = "Host=localhost;Port=5432;Database=AtlasOfMomentsDb;Username=postgres;Password=postgres;";

        // Configure DbContext options
        var optionsBuilder = new DbContextOptionsBuilder<MomentDbContext>();
        optionsBuilder.UseNpgsql(connectionString);

        return new MomentDbContext(optionsBuilder.Options);
    }
}
