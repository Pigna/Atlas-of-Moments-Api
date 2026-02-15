using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

public class TimelineMomentConfiguration : IEntityTypeConfiguration<TimelineMoment>
{
    public void Configure(EntityTypeBuilder<TimelineMoment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(tm => tm.Id);
        builder.Property(tm => tm.DisplayOrder).HasDefaultValue(0);
        builder.HasIndex(tm => new { tm.TimelineId, tm.EventId }).IsUnique();

        builder.HasOne(tm => tm.Timeline)
            .WithMany(t => t.TimelineEvents)
            .HasForeignKey(tm => tm.TimelineId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(tm => tm.Event)
            .WithMany(e => e.TimelineEvents)
            .HasForeignKey(tm => tm.EventId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
