using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Moments;

[DataContract]
public class PutMomentResponse
{
    [DataMember]
    public required MomentViewModel Moment { get; set; }
}
