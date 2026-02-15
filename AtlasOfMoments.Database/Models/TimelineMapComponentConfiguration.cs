using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

public class TimelineMapComponentConfiguration : IEntityTypeConfiguration<TimelineMapComponent>
{
    public void Configure(EntityTypeBuilder<TimelineMapComponent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(tmc => tmc.Id);
        builder.HasIndex(tmc => new
                {
                    tmc.TimelineId,
                    tmc.MapComponentId
                }
            )
            .IsUnique();

        builder.HasOne(tmc => tmc.Timeline)
            .WithMany(t => t.TimelineMapComponents)
            .HasForeignKey(tmc => tmc.TimelineId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(tmc => tmc.MapComponent)
            .WithMany(mc => mc.TimelineMapComponents)
            .HasForeignKey(tmc => tmc.MapComponentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
