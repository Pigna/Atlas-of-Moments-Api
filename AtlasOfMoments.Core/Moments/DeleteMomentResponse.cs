using System;
using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Moments;

[DataContract]
public record DeleteMomentResponse
{
    [DataMember]
    public required bool Success { get; set; }

    [DataMember]
    public required Guid DeletedMomentId { get; set; }
}
