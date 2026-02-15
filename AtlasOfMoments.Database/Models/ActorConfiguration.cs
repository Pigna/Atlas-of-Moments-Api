using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

public class ActorConfiguration : IEntityTypeConfiguration<Actor>
{
    public void Configure(EntityTypeBuilder<Actor> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Name).IsRequired().HasMaxLength(200);
        builder.Property(a => a.Email).HasMaxLength(200);
        builder.Property(a => a.PhoneNumber).HasMaxLength(50);
        builder.Property(a => a.ProfilePictureUrl).HasMaxLength(500);
        builder.Property(a => a.Notes).HasColumnType("nvarchar(max)");

        builder.HasIndex(a => a.UserId);
        builder.HasIndex(a => a.MapComponentId);

        builder.HasOne(a => a.User)
            .WithMany(u => u.Actors)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(a => a.MapComponent)
            .WithMany(mc => mc.Actors)
            .HasForeignKey(a => a.MapComponentId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
