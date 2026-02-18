using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

[DataContract]
public class MomentTag
{
    [DataMember]
    public Guid Id { get; set; }

    [DataMember]
    public Guid MomentId { get; set; }

    [DataMember]
    public Guid TagId { get; set; }

    [DataMember]
    public DateTime AddedAt { get; set; }

    [DataMember]
    public Moment? Moment { get; set; }

    [DataMember]
    public Tag? Tag { get; set; }
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by EF Core")]
internal sealed class MomentTagTypeConfiguration : IEntityTypeConfiguration<MomentTag>
{
    public void Configure(EntityTypeBuilder<MomentTag> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(et => et.Id);
        builder.HasIndex(et => new
                {
                    et.MomentId,
                    et.TagId
                }
            )
            .IsUnique();

        builder.HasOne(et => et.Moment)
            .WithMany(e => e.MomentTags)
            .HasForeignKey(et => et.MomentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(et => et.Tag)
            .WithMany(t => t.MomentTags)
            .HasForeignKey(et => et.TagId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
