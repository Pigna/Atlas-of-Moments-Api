﻿using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using FluentValidation;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Timelines;

[DataContract]
public record PostTimelineRequest : IRequest<WrappedResult<PostTimelineResponse, PostTimelineError>>
{
    [DataMember]
    public required Guid UserId { get; set; }

    [DataMember]
    public required string Name { get; set; }

    [DataMember]
    public string? Description { get; set; }

    [DataMember]
    public bool IsPrimary { get; set; }
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by FluentValidation")]
internal sealed class PostTimelineRequestValidator : AbstractValidator<PostTimelineRequest>
{
    public PostTimelineRequestValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(4000);
    }
}

