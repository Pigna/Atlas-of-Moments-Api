using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

public class MomentActorConfiguration : IEntityTypeConfiguration<MomentActor>
{
    public void Configure(EntityTypeBuilder<MomentActor> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(ea => ea.Id);
        builder.Property(ea => ea.Role).HasConversion<string>().HasMaxLength(50);
        builder.Property(ea => ea.AttendanceStatus).HasConversion<string>().HasMaxLength(50);

        builder.HasIndex(ea => new { ea.EventId, ea.ActorId }).IsUnique();

        builder.HasOne(ea => ea.Event)
            .WithMany(e => e.EventActors)
            .HasForeignKey(ea => ea.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ea => ea.Actor)
            .WithMany(a => a.EventActors)
            .HasForeignKey(ea => ea.ActorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
