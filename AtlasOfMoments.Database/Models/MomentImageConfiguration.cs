using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

public class MomentImageConfiguration : IEntityTypeConfiguration<MomentImage>
{
    public void Configure(EntityTypeBuilder<MomentImage> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(ei => ei.Id);
        builder.Property(ei => ei.ImageUrl).IsRequired().HasMaxLength(500);
        builder.Property(ei => ei.Caption).HasMaxLength(4000);
        builder.HasIndex(ei => ei.MomentId);
    }
}
