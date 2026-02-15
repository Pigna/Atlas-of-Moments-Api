using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

public class MapComponentConfiguration : IEntityTypeConfiguration<MapComponent>
{
    public void Configure(EntityTypeBuilder<MapComponent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(mc => mc.Id);
        builder.Property(mc => mc.Name).IsRequired().HasMaxLength(200);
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
