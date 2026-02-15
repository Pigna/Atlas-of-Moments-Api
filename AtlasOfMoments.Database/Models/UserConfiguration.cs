using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AtlasOfMoments.Database.Models;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Username).IsRequired().HasMaxLength(100);
        builder.Property(u => u.Email).IsRequired().HasMaxLength(200);
        builder.Property(u => u.OAuthProvider).HasMaxLength(50);
        builder.Property(u => u.OAuthProviderId).HasMaxLength(100);
        builder.Property(u => u.ProfilePictureUrl).HasMaxLength(500);
        builder.HasIndex(u => u.Email).IsUnique();
    }
}
