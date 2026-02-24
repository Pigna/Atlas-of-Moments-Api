using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using AtlasOfMoments.Database.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

public class MapComponent
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid? ParentComponentId { get; set; }

    public required string Name { get; set; }

    public MapComponentType ComponentType { get; set; }

    public string? MapType { get; set; }

    public int NestingLevel { get; set; }

    public string? MapImageUrl { get; set; }

    public string? BoundaryData { get; set; }

    public string? CoordinateSystem { get; set; }

    public string? DefaultView { get; set; }

    public string? MomentDisplaySettings { get; set; }

    public string? StyleConfiguration { get; set; }

    public PrivacySetting PrivacySetting { get; set; } = PrivacySetting.Private;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public User? User { get; set; }

    public MapComponent? ParentComponent { get; set; }

    public ICollection<MapComponent> ChildComponents { get; set; } = [];

    public ICollection<MomentMapComponent> MomentMapComponents { get; set; } = [];

    public ICollection<TimelineMapComponent> TimelineMapComponents { get; set; } = [];

    public ICollection<Actor> Actors { get; set; } = [];
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by EF Core")]
internal sealed class MapComponentTypeConfiguration : IEntityTypeConfiguration<MapComponent>
{
    public void Configure(EntityTypeBuilder<MapComponent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(mc => mc.Id);
        builder.Property(mc => mc.Name).HasMaxLength(200);
        builder.Property(mc => mc.MapType).HasMaxLength(100);
        builder.Property(mc => mc.NestingLevel).HasDefaultValue(0);
        builder.Property(mc => mc.MapImageUrl).HasMaxLength(500);
        builder.Property(mc => mc.ComponentType).HasMaxLength(50);
        builder.Property(mc => mc.PrivacySetting).HasMaxLength(50);

        const string columnTypeVarcharMax = "nvarchar(max)";

        builder.Property(mc => mc.BoundaryData).HasColumnType(columnTypeVarcharMax);
        builder.Property(mc => mc.CoordinateSystem).HasColumnType(columnTypeVarcharMax);
        builder.Property(mc => mc.DefaultView).HasColumnType(columnTypeVarcharMax);
        builder.Property(mc => mc.MomentDisplaySettings).HasColumnType(columnTypeVarcharMax);
        builder.Property(mc => mc.StyleConfiguration).HasColumnType(columnTypeVarcharMax);

        builder.HasIndex(mc => mc.UserId);
        builder.HasIndex(mc => mc.ParentComponentId);

        builder.HasOne(mc => mc.ParentComponent)
            .WithMany(mc => mc.ChildComponents)
            .HasForeignKey(mc => mc.ParentComponentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(mc => mc.User)
            .WithMany(u => u.MapComponents)
            .HasForeignKey(mc => mc.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
