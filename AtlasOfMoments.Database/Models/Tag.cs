using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

[DataContract]
public class Tag
{
    [DataMember]
    public Guid Id { get; set; }

    [DataMember]
    public required string Name { get; set; }

    [DataMember]
    public string? Category { get; set; }

    [DataMember]
    public DateTime CreatedAt { get; set; }

    [DataMember]
    public ICollection<MomentTag> MomentTags { get; set; } = [];
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by EF Core")]
internal sealed class TagTypeConfiguration : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Name).HasMaxLength(100);
        builder.Property(t => t.Category).HasMaxLength(100);
        builder.HasIndex(t => t.Name);
    }
}
