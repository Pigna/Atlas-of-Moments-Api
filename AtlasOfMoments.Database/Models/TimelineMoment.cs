using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

public class TimelineMoment
{
    public Guid Id { get; set; }

    public Guid TimelineId { get; set; }

    public Guid MomentId { get; set; }

    public DateTime AddedAt { get; set; }

    public int DisplayOrder { get; set; }

    public Timeline? Timeline { get; set; }

    public Moment? Moment { get; set; }
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by EF Core")]
internal sealed class TimelineMomentTypeConfiguration : IEntityTypeConfiguration<TimelineMoment>
{
    public void Configure(EntityTypeBuilder<TimelineMoment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(tm => tm.Id);
        builder.Property(tm => tm.DisplayOrder).HasDefaultValue(0);
        builder.HasIndex(tm => new
                {
                    tm.TimelineId,
                    tm.MomentId
                }
            )
            .IsUnique();

        builder.HasOne(tm => tm.Timeline)
            .WithMany(t => t.TimelineMoments)
            .HasForeignKey(tm => tm.TimelineId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(tm => tm.Moment)
            .WithMany(e => e.TimelineMoments)
            .HasForeignKey(tm => tm.MomentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
