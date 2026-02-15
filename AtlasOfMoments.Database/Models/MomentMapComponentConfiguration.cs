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
        builder.HasIndex(emc => new
                {
                    emc.MomentId,
                    emc.MapComponentId
                }
            )
            .IsUnique();

        builder.HasOne(emc => emc.Moment)
            .WithMany(e => e.MomentMapComponents)
            .HasForeignKey(emc => emc.MomentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(emc => emc.MapComponent)
            .WithMany(mc => mc.MomentMapComponents)
            .HasForeignKey(emc => emc.MapComponentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
