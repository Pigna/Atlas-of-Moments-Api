using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Users;

[DataContract]
public record GetUserResponse
{
    [DataMember]
    public required UserViewModel User { get; set; }
}
