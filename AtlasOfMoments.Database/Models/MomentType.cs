using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using AtlasOfMoments.Database.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

public class MomentType
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public string? Description { get; set; }

    public MomentCategory Category { get; set; }

    public ICollection<Moment> Moments { get; set; } = [];
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by EF Core")]
internal sealed class MomentTypeTypeConfiguration : IEntityTypeConfiguration<MomentType>
{
    public void Configure(EntityTypeBuilder<MomentType> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(et => et.Id);
        builder.Property(et => et.Name).HasMaxLength(200);
        builder.Property(et => et.Description).HasMaxLength(1000);
        builder.Property(et => et.Category).HasMaxLength(50);
    }
}
