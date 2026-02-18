using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

[DataContract]
public class Actor
{
    [DataMember]
    public Guid Id { get; set; }

    [DataMember]
    public Guid? UserId { get; set; }

    [DataMember]
    public Guid? MapComponentId { get; set; }

    [DataMember]
    public required string Name { get; set; }

    [DataMember]
    public string? Email { get; set; }

    [DataMember]
    public string? PhoneNumber { get; set; }

    [DataMember]
    public string? ProfilePictureUrl { get; set; }

    [DataMember]
    public string? Notes { get; set; }

    [DataMember]
    public DateTime CreatedAt { get; set; }

    [DataMember]
    public DateTime UpdatedAt { get; set; }

    [DataMember]
    public User? User { get; set; }

    [DataMember]
    public MapComponent? MapComponent { get; set; }

    [DataMember]
    public ICollection<MomentActor> MomentActors { get; set; } = [];
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by EF Core")]
internal sealed class ActorTypeConfiguration : IEntityTypeConfiguration<Actor>
{
    public void Configure(EntityTypeBuilder<Actor> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Name).HasMaxLength(200);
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
