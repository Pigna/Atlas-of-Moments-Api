using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AtlasOfMoments.Database.Context;

/// <summary>
/// Factory for creating EventDbContext instances at design time for EF Core migrations.
/// </summary>
public class EventDbContextFactory : IDesignTimeDbContextFactory<EventDbContext>
{
    public EventDbContext CreateDbContext(string[] args)
    {
        const string connectionString = "Host=localhost;Port=5432;Database=AtlasOfMomentsDb;Username=postgres;Password=postgres;";

        // Configure DbContext options
        var optionsBuilder = new DbContextOptionsBuilder<EventDbContext>();
        optionsBuilder.UseNpgsql(connectionString);

        return new EventDbContext(optionsBuilder.Options);
    }
}


