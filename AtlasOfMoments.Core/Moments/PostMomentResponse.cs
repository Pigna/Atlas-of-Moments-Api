using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Moments;

[DataContract]
public record PostMomentResponse
{
    [DataMember]
    public required MomentViewModel Moment { get; set; }
}
