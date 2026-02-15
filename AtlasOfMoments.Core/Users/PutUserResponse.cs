using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Users;

[DataContract]
public class PutUserResponse
{
    [DataMember]
    public required UserViewModel User { get; set; }
}
