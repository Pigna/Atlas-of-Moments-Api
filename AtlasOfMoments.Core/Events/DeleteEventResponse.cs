using System;
using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Events;

[DataContract]
public record DeleteEventResponse
{
    [DataMember]
    public required bool Success { get; set; }
    
    [DataMember]
    public required Guid DeletedEventId { get; set; }
}
