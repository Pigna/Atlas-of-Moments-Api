using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

public class MomentTypeConfiguration : IEntityTypeConfiguration<MomentType>
{
    public void Configure(EntityTypeBuilder<MomentType> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(et => et.Id);
        builder.Property(et => et.Name).IsRequired().HasMaxLength(200);
        builder.Property(et => et.Description).HasMaxLength(1000);
        builder.Property(et => et.Category).HasConversion<string>().HasMaxLength(50);
    }
}
