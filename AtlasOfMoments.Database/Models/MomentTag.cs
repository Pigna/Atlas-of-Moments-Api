using System;

namespace AtlasOfMoments.Database.Models;

public class MomentTag
{
    public Guid Id { get; set; }

    public Guid MomentId { get; set; }

    public Guid TagId { get; set; }

    public DateTime AddedAt { get; set; }

    public Moment? Moment { get; set; }

    public Tag? Tag { get; set; }
}
