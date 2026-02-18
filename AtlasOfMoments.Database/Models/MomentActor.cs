using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using AtlasOfMoments.Database.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

[DataContract]
public class MomentActor
{
    [DataMember]
    public Guid Id { get; set; }

    [DataMember]
    public Guid MomentId { get; set; }

    [DataMember]
    public Guid ActorId { get; set; }

    [DataMember]
    public MomentActorRole Role { get; set; }

    [DataMember]
    public AttendanceStatus AttendanceStatus { get; set; }

    [DataMember]
    public DateTime AddedAt { get; set; }

    [DataMember]
    public DateTime UpdatedAt { get; set; }

    [DataMember]
    public Moment? Moment { get; set; }

    [DataMember]
    public Actor? Actor { get; set; }
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by EF Core")]
internal sealed class MomentActorTypeConfiguration : IEntityTypeConfiguration<MomentActor>
{
    public void Configure(EntityTypeBuilder<MomentActor> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(ea => ea.Id);
        builder.Property(ea => ea.Role).HasConversion<string>().HasMaxLength(50);
        builder.Property(ea => ea.AttendanceStatus).HasConversion<string>().HasMaxLength(50);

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
