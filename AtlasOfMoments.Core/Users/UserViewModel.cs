using System;
using System.Runtime.Serialization;

namespace AtlasOfMoments.Core.Users;

[DataContract]
public record UserViewModel
{
    [DataMember]
    public required Guid UserId { get; set; }

    [DataMember]
    public required string Username { get; set; }

    [DataMember]
    public required string Email { get; set; }

    [DataMember]
    public string? OAuthProvider { get; set; }

    [DataMember]
    public string? ProfilePictureUrl { get; set; }

    [DataMember]
    public required DateTime CreatedAt { get; set; }
}
