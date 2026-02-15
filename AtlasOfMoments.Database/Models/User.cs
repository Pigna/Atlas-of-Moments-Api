using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AtlasOfMoments.Database.Models;

public class User
{
    public Guid Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? OAuthProvider { get; set; }

    [MaxLength(100)]
    public string? OAuthProviderId { get; set; }

    [Url]
    [MaxLength(500)]
    public string? ProfilePictureUrl { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public ICollection<Moment> CreatedMoments { get; set; } = [];

    public ICollection<Timeline> Timelines { get; set; } = [];

    public ICollection<MapComponent> MapComponents { get; set; } = [];

    public ICollection<Actor> Actors { get; set; } = [];
}
