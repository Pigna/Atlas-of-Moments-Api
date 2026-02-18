using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using AtlasOfMoments.Database.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

[DataContract]
public class Moment
{
    [DataMember]
    public Guid Id { get; set; }

    // Required fields
    [DataMember]
    public required string Title { get; set; }

    [DataMember]
    public DateTime DateTime { get; set; }

    // Optional fields
    [DataMember]
    public string? LocationName { get; set; }

    [DataMember]
    public string? Description { get; set; }

    [DataMember]
    public DateTime? EndDateTime { get; set; }

    [DataMember]
    public decimal? Latitude { get; set; }

    [DataMember]
    public decimal? Longitude { get; set; }

    [DataMember]
    public PrivacySetting PrivacySetting { get; set; } = PrivacySetting.Private;

    [DataMember]
    public string? PersonalHighlights { get; set; }

    [DataMember]
    public bool IsOriginal { get; set; } = true;

    // System fields
    [DataMember]
    public Guid CreatedByUserId { get; set; }

    [DataMember]
    public Guid? MomentTypeId { get; set; }

    [DataMember]
    public Guid? OriginalMomentId { get; set; }

    [DataMember]
    public DateTime CreatedAt { get; set; }

    [DataMember]
    public DateTime UpdatedAt { get; set; }

    // Navigation properties
    [DataMember]
    public User? CreatedByUser { get; set; }

    [DataMember]
    public MomentType? MomentType { get; set; }

    [DataMember]
    public Moment? OriginalMoment { get; set; }

    [DataMember]
    public ICollection<MomentImage> Images { get; set; } = [];

    [DataMember]
    public ICollection<MomentTag> MomentTags { get; set; } = [];

    [DataMember]
    public ICollection<MomentActor> MomentActors { get; set; } = [];

    [DataMember]
    public ICollection<TimelineMoment> TimelineMoments { get; set; } = [];

    [DataMember]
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
        builder.Property(e => e.PrivacySetting).HasConversion<string>().HasMaxLength(50);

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
