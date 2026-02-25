using System;
using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Moments;

[DataContract]
public record MomentActorViewModel
{
    [DataMember]
    public required Guid Id { get; init; }

    [DataMember]
    public required Guid ActorId { get; init; }

    [DataMember]
    public required string ActorName { get; init; }

    [DataMember]
    public Guid? UserId { get; init; }

    [DataMember]
    public string? ProfilePictureUrl { get; init; }

    [DataMember]
    public required string Role { get; init; }

    [DataMember]
    public required string AttendanceStatus { get; init; }

    [DataMember]
    public required DateTime AddedAt { get; init; }
}

