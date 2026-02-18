using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

[DataContract]
public class TimelineMoment
{
    [DataMember]
    public Guid Id { get; set; }

    [DataMember]
    public Guid TimelineId { get; set; }

    [DataMember]
    public Guid MomentId { get; set; }

    [DataMember]
    public DateTime AddedAt { get; set; }

    [DataMember]
    public int DisplayOrder { get; set; }

    [DataMember]
    public Timeline? Timeline { get; set; }

    [DataMember]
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
