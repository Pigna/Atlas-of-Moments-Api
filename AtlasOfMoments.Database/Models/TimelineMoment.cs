using System;

namespace AtlasOfMoments.Database.Models;

public class TimelineMoment
{
    public Guid Id { get; set; }
    public Guid TimelineId { get; set; }
    public Guid EventId { get; set; }

    public DateTime AddedAt { get; set; }
    public int DisplayOrder { get; set; }

    public Timeline? Timeline { get; set; }
    public Moment? Event { get; set; }
}
