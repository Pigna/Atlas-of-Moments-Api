using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

public class MomentTag
{
    public Guid Id { get; set; }

    public Guid MomentId { get; set; }

    public Guid TagId { get; set; }

    public DateTime AddedAt { get; set; }

    public Moment? Moment { get; set; }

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
