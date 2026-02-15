using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

public class MomentTagConfiguration : IEntityTypeConfiguration<MomentTag>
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
