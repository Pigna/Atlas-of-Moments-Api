using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AtlasOfMoments.Database.Models.Enums;

namespace AtlasOfMoments.Database.Models;

public class Moment
{
    public Guid Id { get; set; }

    // Required fields
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public DateTime DateTime { get; set; }

    [Required]
    [MaxLength(200)]
    public string LocationName { get; set; } = string.Empty;

    // Optional fields
    [MaxLength(4000)]
    public string? Description { get; set; }

    public DateTime? EndDateTime { get; set; }

    [Range(-90, 90)]
    public decimal? Latitude { get; set; }

    [Range(-180, 180)]
    public decimal? Longitude { get; set; }

    public PrivacySetting PrivacySetting { get; set; } = PrivacySetting.Private;
    public string? PersonalHighlights { get; set; }
    public bool IsOriginal { get; set; } = true;

    // System fields
    public Guid CreatedByUserId { get; set; }
    public Guid? EventTypeId { get; set; }
    public Guid? OriginalEventId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation properties
    public User? CreatedByUser { get; set; }
    public MomentType? EventType { get; set; }
    public Moment? OriginalEvent { get; set; }
    public ICollection<MomentImage> Images { get; set; } = new List<MomentImage>();
    public ICollection<MomentTag> EventTags { get; set; } = new List<MomentTag>();
    public ICollection<MomentActor> EventActors { get; set; } = new List<MomentActor>();
    public ICollection<TimelineMoment> TimelineEvents { get; set; } = new List<TimelineMoment>();
    public ICollection<MomentMapComponent> EventMapComponents { get; set; } = new List<MomentMapComponent>();
}
