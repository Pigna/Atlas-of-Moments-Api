using System;
using AtlasOfMoments.Database.Models.Enums;

namespace AtlasOfMoments.Database.Models;

public class MomentActor
{
    public Guid Id { get; set; }

    public Guid MomentId { get; set; }

    public Guid ActorId { get; set; }

    public MomentActorRole Role { get; set; }

    public AttendanceStatus AttendanceStatus { get; set; }

    public DateTime AddedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public Moment? Moment { get; set; }

    public Actor? Actor { get; set; }
}
