using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AtlasOfMoments.Database.Models.Enums;

namespace AtlasOfMoments.Database.Models;

public class Timeline
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string? Description { get; set; }
    public bool IsPrimary { get; set; }
    public PrivacySetting PrivacySetting { get; set; } = PrivacySetting.Private;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User? User { get; set; }
    public ICollection<TimelineMoment> TimelineEvents { get; set; } = new List<TimelineMoment>();
    public ICollection<TimelineMapComponent> TimelineMapComponents { get; set; } = new List<TimelineMapComponent>();
}
