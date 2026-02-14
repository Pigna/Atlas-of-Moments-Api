using AtlasOfMoments.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace AtlasOfMoments.Database.Context;

public class EventDbContext(DbContextOptions<EventDbContext> options) : DbContext(options)
{
    public DbSet<Event> Events { get; set; }
}
