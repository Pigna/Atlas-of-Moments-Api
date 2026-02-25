using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

public class MomentImageActor
{
    public Guid Id { get; set; }

    public Guid MomentImageId { get; set; }

    public Guid ActorId { get; set; }

    public DateTime AddedAt { get; set; }

    public MomentImage? MomentImage { get; set; }

    public Actor? Actor { get; set; }
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by EF Core")]
internal sealed class MomentImageActorTypeConfiguration : IEntityTypeConfiguration<MomentImageActor>
{
    public void Configure(EntityTypeBuilder<MomentImageActor> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(mia => mia.Id);
        builder.HasIndex(mia => new { mia.MomentImageId, mia.ActorId }).IsUnique();

        builder.HasOne(mia => mia.MomentImage)
            .WithMany(mi => mi.MomentImageActors)
            .HasForeignKey(mia => mia.MomentImageId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(mia => mia.Actor)
            .WithMany(a => a.MomentImageActors)
            .HasForeignKey(mia => mia.ActorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

