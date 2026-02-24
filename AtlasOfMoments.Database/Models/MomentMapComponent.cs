using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

public class MomentMapComponent
{
    public Guid Id { get; set; }

    public Guid MomentId { get; set; }

    public Guid MapComponentId { get; set; }

    public decimal? CoordinateX { get; set; }

    public decimal? CoordinateY { get; set; }

    public DateTime AddedAt { get; set; }

    public Moment? Moment { get; set; }

    public MapComponent? MapComponent { get; set; }
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by EF Core")]
internal sealed class MomentMapComponentTypeConfiguration : IEntityTypeConfiguration<MomentMapComponent>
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
