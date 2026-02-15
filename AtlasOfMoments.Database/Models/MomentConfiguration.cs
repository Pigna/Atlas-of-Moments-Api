using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

public class MomentConfiguration : IEntityTypeConfiguration<Moment>
{
    public void Configure(EntityTypeBuilder<Moment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Title).IsRequired().HasMaxLength(200);
        builder.Property(e => e.LocationName).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Description).HasMaxLength(4000);
        builder.Property(e => e.PersonalHighlights).HasMaxLength(4000);
        builder.Property(e => e.Latitude).HasPrecision(9, 6);
        builder.Property(e => e.Longitude).HasPrecision(9, 6);
        builder.Property(e => e.IsOriginal).HasDefaultValue(true);
        builder.Property(e => e.PrivacySetting).HasConversion<string>().HasMaxLength(50);

        builder.HasIndex(e => e.CreatedByUserId);
        builder.HasIndex(e => e.EventTypeId);
        builder.HasIndex(e => e.OriginalEventId);

        builder.HasOne(e => e.CreatedByUser)
            .WithMany(u => u.CreatedEvents)
            .HasForeignKey(e => e.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.EventType)
            .WithMany(et => et.Moments)
            .HasForeignKey(e => e.EventTypeId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(e => e.OriginalEvent)
            .WithMany()
            .HasForeignKey(e => e.OriginalEventId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
