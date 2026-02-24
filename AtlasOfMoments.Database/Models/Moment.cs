using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using AtlasOfMoments.Database.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

public class Moment
{
    public Guid Id { get; set; }

    // Required fields
    public required string Title { get; set; }

    public DateTime DateTime { get; set; }

    // Optional fields
    public string? LocationName { get; set; }

    public string? Description { get; set; }

    public DateTime? EndDateTime { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public PrivacySetting PrivacySetting { get; set; } = PrivacySetting.Private;

    public string? PersonalHighlights { get; set; }

    public bool IsOriginal { get; set; } = true;

    // System fields
    public Guid CreatedByUserId { get; set; }

    public Guid? MomentTypeId { get; set; }

    public Guid? OriginalMomentId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    // Navigation properties
    public User? CreatedByUser { get; set; }

    public MomentType? MomentType { get; set; }

    public Moment? OriginalMoment { get; set; }

    public ICollection<MomentImage> Images { get; set; } = [];

    public ICollection<MomentTag> MomentTags { get; set; } = [];

    public ICollection<MomentActor> MomentActors { get; set; } = [];

    public ICollection<TimelineMoment> TimelineMoments { get; set; } = [];

    public ICollection<MomentMapComponent> MomentMapComponents { get; set; } = [];
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by EF Core")]
internal sealed class MomentTypeConfiguration : IEntityTypeConfiguration<Moment>
{
    public void Configure(EntityTypeBuilder<Moment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Title).HasMaxLength(200);
        builder.Property(e => e.LocationName).HasMaxLength(200);
        builder.Property(e => e.Description).HasMaxLength(4000);
        builder.Property(e => e.PersonalHighlights).HasMaxLength(4000);
        builder.Property(e => e.Latitude).HasPrecision(9, 6);
        builder.Property(e => e.Longitude).HasPrecision(9, 6);
        builder.Property(e => e.IsOriginal).HasDefaultValue(true);
        builder.Property(e => e.PrivacySetting).HasMaxLength(50);

        builder.HasIndex(e => e.CreatedByUserId);
        builder.HasIndex(e => e.MomentTypeId);
        builder.HasIndex(e => e.OriginalMomentId);

        builder.HasOne(e => e.CreatedByUser)
            .WithMany(u => u.CreatedMoments)
            .HasForeignKey(e => e.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.MomentType)
            .WithMany(et => et.Moments)
            .HasForeignKey(e => e.MomentTypeId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(e => e.OriginalMoment)
            .WithMany()
            .HasForeignKey(e => e.OriginalMomentId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
