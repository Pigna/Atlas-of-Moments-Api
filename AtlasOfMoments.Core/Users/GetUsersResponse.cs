using System.Collections.Generic;
using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Users;

[DataContract]
public class GetUsersResponse
{
    [DataMember]
    public IEnumerable<UserViewModel> Users { get; set; } = new List<UserViewModel>();
}
