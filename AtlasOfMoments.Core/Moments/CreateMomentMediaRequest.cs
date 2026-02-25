using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using FluentValidation;

namespace AtlasOfMoments.Core.Moments;

[DataContract]
public record CreateMomentMediaRequest
{
    [DataMember]
    public required string MediaUrl { get; init; }

    [DataMember]
    public required string MediaType { get; init; } // "Image" or "Video"

    [DataMember]
    public string? Title { get; init; }

    [DataMember]
    public string? Caption { get; init; }

    [DataMember]
    public int DisplayOrder { get; init; }

    [DataMember]
    public List<Guid> TaggedActorIds { get; init; } = [];
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by FluentValidation")]
internal sealed class CreateMomentMediaRequestValidator : AbstractValidator<CreateMomentMediaRequest>
{
    public CreateMomentMediaRequestValidator()
    {
        RuleFor(x => x.MediaUrl)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(x => x.MediaType)
            .NotEmpty()
            .Must(x => x == "Image" || x == "Video")
            .WithMessage("MediaType must be either 'Image' or 'Video'");

        RuleFor(x => x.Title)
            .MaximumLength(200);

        RuleFor(x => x.Caption)
            .MaximumLength(4000);

        RuleFor(x => x.DisplayOrder)
            .GreaterThanOrEqualTo(0);
    }
}

