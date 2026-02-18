using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

[DataContract]
public class MomentImage
{
    [DataMember]
    public Guid Id { get; set; }

    [DataMember]
    public Guid MomentId { get; set; }

    [DataMember]
    public required Uri ImageUrl { get; set; }

    [DataMember]
    public string? Caption { get; set; }

    [DataMember]
    public int DisplayOrder { get; set; }

    [DataMember]
    public DateTime UploadedAt { get; set; }

    [DataMember]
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
