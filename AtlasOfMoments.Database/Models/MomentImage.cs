using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

public class MomentImage
{
    public Guid Id { get; set; }

    public Guid MomentId { get; set; }

    public required Uri ImageUrl { get; set; }

    public string? Caption { get; set; }

    public int DisplayOrder { get; set; }

    public DateTime UploadedAt { get; set; }

    public Moment? Moment { get; set; }
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by EF Core")]
internal sealed class MomentImageTypeConfiguration : IEntityTypeConfiguration<MomentImage>
{
    public void Configure(EntityTypeBuilder<MomentImage> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(ei => ei.Id);
        builder.Property(ei => ei.ImageUrl).HasMaxLength(500);
        builder.Property(ei => ei.Caption).HasMaxLength(4000);
        builder.HasIndex(ei => ei.MomentId);

        builder.HasOne(ei => ei.Moment)
            .WithMany(e => e.Images)
            .HasForeignKey(ei => ei.MomentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
