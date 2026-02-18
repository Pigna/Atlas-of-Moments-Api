using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using AtlasOfMoments.Database.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

[DataContract]
public class Timeline
{
    [DataMember]
    public Guid Id { get; set; }

    [DataMember]
    public Guid UserId { get; set; }

    [DataMember]
    public required string Name { get; set; }

    [DataMember]
    public string? Description { get; set; }

    [DataMember]
    public bool IsPrimary { get; set; }

    [DataMember]
    public PrivacySetting PrivacySetting { get; set; } = PrivacySetting.Private;

    [DataMember]
    public DateTime CreatedAt { get; set; }

    [DataMember]
    public DateTime UpdatedAt { get; set; }

    [DataMember]
    public User? User { get; set; }

    [DataMember]
    public ICollection<TimelineMoment> TimelineMoments { get; set; } = [];

    [DataMember]
    public ICollection<TimelineMapComponent> TimelineMapComponents { get; set; } = [];
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by EF Core")]
internal sealed class TimelineTypeConfiguration : IEntityTypeConfiguration<Timeline>
{
    public void Configure(EntityTypeBuilder<Timeline> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Name).HasMaxLength(200);
        builder.Property(t => t.Description).HasMaxLength(4000);
        builder.Property(t => t.PrivacySetting).HasConversion<string>().HasMaxLength(50);

        builder.HasOne(t => t.User)
            .WithMany(u => u.Timelines)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
