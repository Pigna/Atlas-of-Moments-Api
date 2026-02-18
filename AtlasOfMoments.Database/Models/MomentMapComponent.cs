using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

[DataContract]
public class MomentMapComponent
{
    [DataMember]
    public Guid Id { get; set; }

    [DataMember]
    public Guid MomentId { get; set; }

    [DataMember]
    public Guid MapComponentId { get; set; }

    [DataMember]
    public decimal? CoordinateX { get; set; }

    [DataMember]
    public decimal? CoordinateY { get; set; }

    [DataMember]
    public DateTime AddedAt { get; set; }

    [DataMember]
    public Moment? Moment { get; set; }

    [DataMember]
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
