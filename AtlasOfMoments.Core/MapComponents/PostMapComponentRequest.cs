﻿using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using FluentValidation;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.MapComponents;

[DataContract]
public record PostMapComponentRequest : IRequest<WrappedResult<PostMapComponentResponse, PostMapComponentError>>
{
    [DataMember]
    public required Guid UserId { get; set; }

    [DataMember]
    public required string Name { get; set; }

    [DataMember]
    public string? MapType { get; set; }

    [DataMember]
    public int NestingLevel { get; set; }

    [DataMember]
    public Guid? ParentComponentId { get; set; }
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by FluentValidation")]
internal sealed class PostMapComponentRequestValidator : AbstractValidator<PostMapComponentRequest>
{
    public PostMapComponentRequestValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.MapType)
            .MaximumLength(100);

        RuleFor(x => x.NestingLevel)
            .InclusiveBetween(0, 10);
    }
}

