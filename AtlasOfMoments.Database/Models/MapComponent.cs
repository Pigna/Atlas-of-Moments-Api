using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using AtlasOfMoments.Database.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

[DataContract]
public class MapComponent
{
    [DataMember]
    public Guid Id { get; set; }

    [DataMember]
    public Guid UserId { get; set; }

    [DataMember]
    public Guid? ParentComponentId { get; set; }

    [DataMember]
    public required string Name { get; set; }

    [DataMember]
    public MapComponentType ComponentType { get; set; }

    [DataMember]
    public string? MapType { get; set; }

    [DataMember]
    public int NestingLevel { get; set; }

    [DataMember]
    public string? MapImageUrl { get; set; }

    [DataMember]
    public string? BoundaryData { get; set; }

    [DataMember]
    public string? CoordinateSystem { get; set; }

    [DataMember]
    public string? DefaultView { get; set; }

    [DataMember]
    public string? MomentDisplaySettings { get; set; }

    [DataMember]
    public string? StyleConfiguration { get; set; }

    [DataMember]
    public PrivacySetting PrivacySetting { get; set; } = PrivacySetting.Private;

    [DataMember]
    public DateTime CreatedAt { get; set; }

    [DataMember]
    public DateTime UpdatedAt { get; set; }

    [DataMember]
    public User? User { get; set; }

    [DataMember]
    public MapComponent? ParentComponent { get; set; }

    [DataMember]
    public ICollection<MapComponent> ChildComponents { get; set; } = [];

    [DataMember]
    public ICollection<MomentMapComponent> MomentMapComponents { get; set; } = [];

    [DataMember]
    public ICollection<TimelineMapComponent> TimelineMapComponents { get; set; } = [];

    [DataMember]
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
        builder.Property(mc => mc.ComponentType).HasConversion<string>().HasMaxLength(50);
        builder.Property(mc => mc.PrivacySetting).HasConversion<string>().HasMaxLength(50);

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
