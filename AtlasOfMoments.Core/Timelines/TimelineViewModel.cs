using System;
using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Timelines;

[DataContract]
public record TimelineViewModel
{
    [DataMember]
    public required Guid TimelineId { get; set; }

    [DataMember]
    public required Guid UserId { get; set; }

    [DataMember]
    public required string Name { get; set; }

    [DataMember]
    public string? Description { get; set; }

    [DataMember]
    public required bool IsPrimary { get; set; }

    [DataMember]
    public required DateTime CreatedAt { get; set; }
}
