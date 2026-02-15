using System;

namespace AtlasOfMoments.Database.Models;

public class TimelineMapComponent
{
    public Guid Id { get; set; }

    public Guid TimelineId { get; set; }

    public Guid MapComponentId { get; set; }

    public string? DisplaySettings { get; set; }

    public bool IsDefaultMap { get; set; }

    public DateTime AddedAt { get; set; }

    public Timeline? Timeline { get; set; }

    public MapComponent? MapComponent { get; set; }
}
