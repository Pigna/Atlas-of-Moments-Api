using System;

namespace AtlasOfMoments.Database.Models;

public class MomentMapComponent
{
    public Guid Id { get; set; }
    public Guid EventId { get; set; }
    public Guid MapComponentId { get; set; }

    public decimal? CoordinateX { get; set; }
    public decimal? CoordinateY { get; set; }
    public DateTime AddedAt { get; set; }

    public Moment? Event { get; set; }
    public MapComponent? MapComponent { get; set; }
}
