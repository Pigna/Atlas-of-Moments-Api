using System;
using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Moments;

[DataContract]
public record TagViewModel
{
    [DataMember]
    public required Guid TagId { get; init; }

    [DataMember]
    public required string Name { get; init; }

    [DataMember]
    public string? Category { get; init; }
}

