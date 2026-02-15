using System;
using System.Runtime.Serialization;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Users;

[DataContract]
public class PutUserRequest : IRequest<WrappedResult<PutUserResponse, PutUserError>>
{
    [DataMember]
    public required Guid Id { get; set; }

    [DataMember]
    public required string Username { get; set; }

    [DataMember]
    public required string Email { get; set; }

    [DataMember]
    public string? OAuthProvider { get; set; }

    [DataMember]
    public string? OAuthProviderId { get; set; }

    [DataMember]
    public string? ProfilePictureUrl { get; set; }
}
