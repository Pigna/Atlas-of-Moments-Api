using System;
using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Moments;

[DataContract]
public record ActorViewModel
{
    [DataMember]
    public required Guid ActorId { get; init; }

    [DataMember]
    public required string Name { get; init; }

    [DataMember]
    public Guid? UserId { get; init; }

    [DataMember]
    public string? ProfilePictureUrl { get; init; }
}

