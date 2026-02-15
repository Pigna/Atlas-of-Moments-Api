using System;
using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.MapComponents;

[DataContract]
public record MapComponentViewModel
{
    [DataMember]
    public required Guid MapComponentId { get; set; }

    [DataMember]
    public required Guid UserId { get; set; }

    [DataMember]
    public required string Name { get; set; }

    [DataMember]
    public string? MapType { get; set; }

    [DataMember]
    public required int NestingLevel { get; set; }

    [DataMember]
    public required DateTime CreatedAt { get; set; }
}
