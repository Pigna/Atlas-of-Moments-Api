using System;
using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.MapComponents;

[DataContract]
public record DeleteMapComponentResponse
{
    [DataMember]
    public required bool Success { get; set; }

    [DataMember]
    public required Guid DeletedMapComponentId { get; set; }
}
