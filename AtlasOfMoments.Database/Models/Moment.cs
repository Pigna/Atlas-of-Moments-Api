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

    public Guid? MomentTypeId { get; set; }

    public Guid? OriginalMomentId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    // Navigation properties
    public User? CreatedByUser { get; set; }

    public MomentType? MomentType { get; set; }

    public Moment? OriginalMoment { get; set; }

    public ICollection<MomentImage> Images { get; set; } = [];

    public ICollection<MomentTag> MomentTags { get; set; } = [];

    public ICollection<MomentActor> MomentActors { get; set; } = [];

    public ICollection<TimelineMoment> TimelineMoments { get; set; } = [];

    public ICollection<MomentMapComponent> MomentMapComponents { get; set; } = [];
}
