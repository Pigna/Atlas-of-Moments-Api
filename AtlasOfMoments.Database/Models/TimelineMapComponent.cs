using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

public class TimelineMapComponent
{
    public Guid Id { get; set; }

    public Guid TimelineId { get; set; }

    public Guid MapComponentId { get; set; }

    public string? DisplaySettings { get; set; }

    public bool IsDefaultMap { get; set; }

    public DateTime AddedAt { get; set; }

    public Timeline? Timeline { get; set; }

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
