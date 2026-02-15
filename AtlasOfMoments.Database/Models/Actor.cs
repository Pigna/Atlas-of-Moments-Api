using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AtlasOfMoments.Database.Models;

public class Actor
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public Guid? MapComponentId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [EmailAddress]
    [MaxLength(200)]
    public string? Email { get; set; }

    [Phone]
    [MaxLength(50)]
    public string? PhoneNumber { get; set; }

    [Url]
    [MaxLength(500)]
    public string? ProfilePictureUrl { get; set; }

    [MaxLength(4000)]
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User? User { get; set; }
    public MapComponent? MapComponent { get; set; }
    public ICollection<MomentActor> EventActors { get; set; } = new List<MomentActor>();
}
