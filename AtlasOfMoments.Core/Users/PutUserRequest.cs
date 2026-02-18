using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using FluentValidation;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Users;

[DataContract]
public record PutUserRequest : IRequest<WrappedResult<PutUserResponse, PutUserError>>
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
    public Uri? ProfilePictureUrl { get; set; }
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by FluentValidation")]
internal sealed class PutUserRequestValidator : AbstractValidator<PutUserRequest>
{
    public PutUserRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Username)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(200);

        RuleFor(x => x.OAuthProvider)
            .MaximumLength(50);

        RuleFor(x => x.OAuthProviderId)
            .MaximumLength(100);
    }
}

