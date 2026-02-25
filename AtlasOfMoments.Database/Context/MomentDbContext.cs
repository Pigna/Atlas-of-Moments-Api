using System;
using System.Reflection;
using AtlasOfMoments.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace AtlasOfMoments.Database.Context;

public class MomentDbContext(DbContextOptions<MomentDbContext> options) : DbContext(options)
{
    public DbSet<Moment> Moments { get; set; }

    public DbSet<User> Users { get; set; }

    public DbSet<Timeline> Timelines { get; set; }

    public DbSet<MapComponent> MapComponents { get; set; }

    public DbSet<Actor> Actors { get; set; }

    public DbSet<MomentActor> MomentActors { get; set; }

    public DbSet<MomentImageActor> MomentImageActors { get; set; }

    public DbSet<TimelineMoment> TimelineMoments { get; set; }

    public DbSet<MomentMapComponent> MomentMapComponents { get; set; }

    public DbSet<TimelineMapComponent> TimelineMapComponents { get; set; }

    public DbSet<MomentType> MomentTypes { get; set; }

    public DbSet<MomentImage> MomentImages { get; set; }

    public DbSet<MomentTag> MomentTags { get; set; }

    public DbSet<Tag> Tags { get; set; }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        ArgumentNullException.ThrowIfNull(configurationBuilder);

        // Configure all enums to be stored as strings in the database
        configurationBuilder.Properties<Enum>()
            .HaveConversion<string>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        // Apply all IEntityTypeConfiguration<T> implementations from this assembly.
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
