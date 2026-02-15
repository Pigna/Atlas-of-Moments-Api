using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Moments;

[DataContract]
public record GetMomentResponse
{
    [DataMember]
    public required MomentViewModel Moment { get; set; }
}
