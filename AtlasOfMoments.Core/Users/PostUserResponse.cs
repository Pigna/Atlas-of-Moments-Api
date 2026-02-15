using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Users;

[DataContract]
public record PostUserResponse
{
    [DataMember]
    public required UserViewModel User { get; set; }
}
