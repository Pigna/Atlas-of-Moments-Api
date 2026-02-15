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
        builder.HasIndex(tm => new
                {
                    tm.TimelineId,
                    tm.MomentId
                }
            )
            .IsUnique();

        builder.HasOne(tm => tm.Timeline)
            .WithMany(t => t.TimelineMoments)
            .HasForeignKey(tm => tm.TimelineId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(tm => tm.Moment)
            .WithMany(e => e.TimelineMoments)
            .HasForeignKey(tm => tm.MomentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
