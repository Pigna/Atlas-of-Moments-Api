using System;
using System.Diagnostics.CodeAnalysis;
using AtlasOfMoments.Database.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

public class MomentActor
{
    public Guid Id { get; set; }

    public Guid MomentId { get; set; }

    public Guid ActorId { get; set; }

    public MomentActorRole Role { get; set; }

    public AttendanceStatus AttendanceStatus { get; set; }

    public DateTime AddedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public Moment? Moment { get; set; }

    public Actor? Actor { get; set; }
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by EF Core")]
internal sealed class MomentActorTypeConfiguration : IEntityTypeConfiguration<MomentActor>
{
    public void Configure(EntityTypeBuilder<MomentActor> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(ea => ea.Id);
        builder.Property(ea => ea.Role).HasMaxLength(50);
        builder.Property(ea => ea.AttendanceStatus).HasMaxLength(50);

        builder.HasIndex(ea => new
                {
                    ea.MomentId,
                    ea.ActorId
                }
            )
            .IsUnique();

        builder.HasOne(ea => ea.Moment)
            .WithMany(e => e.MomentActors)
            .HasForeignKey(ea => ea.MomentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ea => ea.Actor)
            .WithMany(a => a.MomentActors)
            .HasForeignKey(ea => ea.ActorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
