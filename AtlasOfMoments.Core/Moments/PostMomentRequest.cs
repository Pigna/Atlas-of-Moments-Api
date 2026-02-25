using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using FluentValidation;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Moments;

[DataContract]
public record PostMomentRequest : IRequest<WrappedResult<PostMomentResponse, PostMomentError>>
{
    [DataMember]
    public required Guid TimelineId { get; init; }

    [DataMember]
    public required Guid CreatedByUserId { get; init; } // TODO: Replace with Auth0 user ID when authentication is implemented

    [DataMember]
    public required string Title { get; init; }

    [DataMember]
    public string? Description { get; init; }

    [DataMember]
    public required DateTime DateTime { get; init; }

    [DataMember]
    public string? LocationName { get; init; }

    [DataMember]
    public decimal? Latitude { get; init; }

    [DataMember]
    public decimal? Longitude { get; init; }

    [DataMember]
    public DateTime? EndDateTime { get; init; }

    [DataMember]
    public Guid? MomentTypeId { get; init; }

    [DataMember]
    public string PrivacySetting { get; init; } = "Private";

    [DataMember]
    public string? PersonalHighlights { get; init; }

    [DataMember]
    public List<CreateMomentMediaRequest> Media { get; init; } = [];

    [DataMember]
    public List<Guid> ActorIds { get; init; } = [];

    [DataMember]
    public List<Guid> TagIds { get; init; } = [];
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by FluentValidation")]
internal sealed class PostMomentRequestValidator : AbstractValidator<PostMomentRequest>
{
    public PostMomentRequestValidator()
    {
        RuleFor(x => x.TimelineId)
            .NotEmpty();

        RuleFor(x => x.CreatedByUserId)
            .NotEmpty();

        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(4000);

        RuleFor(x => x.DateTime)
            .NotEmpty();

        RuleFor(x => x.LocationName)
            .MaximumLength(200);

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90)
            .When(x => x.Latitude.HasValue);

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180)
            .When(x => x.Longitude.HasValue);

        RuleFor(x => x.PrivacySetting)
            .NotEmpty()
            .Must(x => x == "Private" || x == "Public")
            .WithMessage("PrivacySetting must be either 'Private' or 'Public'");

        RuleFor(x => x.PersonalHighlights)
            .MaximumLength(4000);

        RuleForEach(x => x.Media)
            .SetValidator(new CreateMomentMediaRequestValidator());
    }
}

