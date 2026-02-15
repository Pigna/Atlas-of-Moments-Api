using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AtlasOfMoments.Database.Models.Enums;

namespace AtlasOfMoments.Database.Models;

public class MapComponent
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid? ParentComponentId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public MapComponentType ComponentType { get; set; }

    [MaxLength(100)]
    public string? MapType { get; set; }

    [Range(0, 10)]
    public int NestingLevel { get; set; }

    [Url]
    [MaxLength(500)]
    public string? MapImageUrl { get; set; }
    public string? BoundaryData { get; set; }
    public string? CoordinateSystem { get; set; }
    public string? DefaultView { get; set; }
    public string? EventDisplaySettings { get; set; }
    public string? StyleConfiguration { get; set; }
    public PrivacySetting PrivacySetting { get; set; } = PrivacySetting.Private;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User? User { get; set; }
    public MapComponent? ParentComponent { get; set; }
    public ICollection<MapComponent> ChildComponents { get; set; } = new List<MapComponent>();
    public ICollection<MomentMapComponent> EventMapComponents { get; set; } = new List<MomentMapComponent>();
    public ICollection<TimelineMapComponent> TimelineMapComponents { get; set; } = new List<TimelineMapComponent>();
    public ICollection<Actor> Actors { get; set; } = new List<Actor>();
}
