using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

public class MomentMapComponentConfiguration : IEntityTypeConfiguration<MomentMapComponent>
{
    public void Configure(EntityTypeBuilder<MomentMapComponent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(emc => emc.Id);
        builder.Property(emc => emc.CoordinateX).HasPrecision(18, 6);
        builder.Property(emc => emc.CoordinateY).HasPrecision(18, 6);
        builder.HasIndex(emc => new { emc.EventId, emc.MapComponentId }).IsUnique();

        builder.HasOne(emc => emc.Event)
            .WithMany(e => e.EventMapComponents)
            .HasForeignKey(emc => emc.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(emc => emc.MapComponent)
            .WithMany(mc => mc.EventMapComponents)
            .HasForeignKey(emc => emc.MapComponentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
