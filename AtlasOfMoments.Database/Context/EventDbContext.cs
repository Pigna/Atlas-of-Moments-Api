using AtlasOfMoments.Database.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace AtlasOfMoments.Database.Context;

public class EventDbContext(DbContextOptions<EventDbContext> options) : DbContext(options)
{
    public DbSet<Moment> Events { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Timeline> Timelines { get; set; }
    public DbSet<MapComponent> MapComponents { get; set; }
    public DbSet<Actor> Actors { get; set; }
    public DbSet<MomentActor> EventActors { get; set; }
    public DbSet<TimelineMoment> TimelineEvents { get; set; }
    public DbSet<MomentMapComponent> EventMapComponents { get; set; }
    public DbSet<TimelineMapComponent> TimelineMapComponents { get; set; }
    public DbSet<MomentType> EventTypes { get; set; }
    public DbSet<MomentImage> EventImages { get; set; }
    public DbSet<MomentTag> EventTags { get; set; }
    public DbSet<Tag> Tags { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Apply all IEntityTypeConfiguration<T> implementations from this assembly.
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
