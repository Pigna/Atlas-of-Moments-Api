using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

[DataContract]
public class TimelineMapComponent
{
    [DataMember]
    public Guid Id { get; set; }

    [DataMember]
    public Guid TimelineId { get; set; }

    [DataMember]
    public Guid MapComponentId { get; set; }

    [DataMember]
    public string? DisplaySettings { get; set; }

    [DataMember]
    public bool IsDefaultMap { get; set; }

    [DataMember]
    public DateTime AddedAt { get; set; }

    [DataMember]
    public Timeline? Timeline { get; set; }

    [DataMember]
    public MapComponent? MapComponent { get; set; }
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by EF Core")]
internal sealed class TimelineMapComponentTypeConfiguration : IEntityTypeConfiguration<TimelineMapComponent>
{
    public void Configure(EntityTypeBuilder<TimelineMapComponent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(tmc => tmc.Id);
        builder.Property(tmc => tmc.DisplaySettings).HasColumnType("nvarchar(max)");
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
