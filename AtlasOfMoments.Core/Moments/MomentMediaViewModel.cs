using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Moments;

[DataContract]
public record MomentMediaViewModel
{
    [DataMember]
    public required Guid Id { get; init; }

    [DataMember]
    public required string MediaUrl { get; init; }

    [DataMember]
    public required string MediaType { get; init; } // "Image" or "Video"

    [DataMember]
    public string? Title { get; init; }

    [DataMember]
    public string? Caption { get; init; }

    [DataMember]
    public required int DisplayOrder { get; init; }

    [DataMember]
    public required DateTime UploadedAt { get; init; }

    [DataMember]
    public List<ActorViewModel> TaggedActors { get; init; } = [];
}

