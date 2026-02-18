using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

[DataContract]
public class User
{
    [DataMember]
    public Guid Id { get; set; }

    [DataMember]
    public required string Username { get; set; }

    [DataMember]
    public required string Email { get; set; }

    [DataMember]
    public string? OAuthProvider { get; set; }

    [DataMember]
    public string? OAuthProviderId { get; set; }

    [DataMember]
    public Uri? ProfilePictureUrl { get; set; }

    [DataMember]
    public DateTime CreatedAt { get; set; }

    [DataMember]
    public DateTime UpdatedAt { get; set; }

    [DataMember]
    public ICollection<Moment> CreatedMoments { get; set; } = [];

    [DataMember]
    public ICollection<Timeline> Timelines { get; set; } = [];

    [DataMember]
    public ICollection<MapComponent> MapComponents { get; set; } = [];

    [DataMember]
    public ICollection<Actor> Actors { get; set; } = [];
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by EF Core")]
internal sealed class UserTypeConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Username).HasMaxLength(100);
        builder.Property(u => u.Email).HasMaxLength(200);
        builder.Property(u => u.OAuthProvider).HasMaxLength(50);
        builder.Property(u => u.OAuthProviderId).HasMaxLength(100);
        builder.Property(u => u.ProfilePictureUrl).HasMaxLength(500);
        builder.HasIndex(u => u.Email).IsUnique();
    }
}
