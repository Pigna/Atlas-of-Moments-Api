using System.Collections.ObjectModel;
using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Moments;

[DataContract]
public record GetMomentsByTimelineResponse
{
    [DataMember]
    public required Collection<MomentViewModel> Moments { get; init; }
}

