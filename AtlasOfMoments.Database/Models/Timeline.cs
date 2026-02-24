using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using AtlasOfMoments.Database.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

public class Timeline
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public required string Name { get; set; }

    public string? Description { get; set; }

    public bool IsPrimary { get; set; }

    public PrivacySetting PrivacySetting { get; set; } = PrivacySetting.Private;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public User? User { get; set; }

    public ICollection<TimelineMoment> TimelineMoments { get; set; } = [];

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
        builder.Property(t => t.PrivacySetting).HasMaxLength(50);

        builder.HasOne(t => t.User)
            .WithMany(u => u.Timelines)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
