using System;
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
    public required string Title { get; set; }

    [DataMember]
    public string Description { get; set; } = string.Empty;

    [DataMember]
    public required DateTime DateTime { get; set; }
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by FluentValidation")]
internal sealed class PostMomentRequestValidator : AbstractValidator<PostMomentRequest>
{
    public PostMomentRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(4000);

        RuleFor(x => x.DateTime)
            .NotEmpty();
    }
}

