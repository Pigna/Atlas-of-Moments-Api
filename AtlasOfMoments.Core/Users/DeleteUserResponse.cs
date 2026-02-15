using System;
using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Users;

[DataContract]
public record DeleteUserResponse
{
    [DataMember]
    public required bool Success { get; set; }

    [DataMember]
    public required Guid DeletedUserId { get; set; }
}
