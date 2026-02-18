using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using AtlasOfMoments.Database.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

[DataContract]
public class MomentType
{
    [DataMember]
    public Guid Id { get; set; }

    [DataMember]
    public required string Name { get; set; }

    [DataMember]
    public string? Description { get; set; }

    [DataMember]
    public MomentCategory Category { get; set; }

    [DataMember]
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
        builder.Property(et => et.Category).HasConversion<string>().HasMaxLength(50);
    }
}
