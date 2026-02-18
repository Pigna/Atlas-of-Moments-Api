using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using FluentValidation;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Moments;

[DataContract]
public record PutMomentRequest : IRequest<WrappedResult<PutMomentResponse, PutMomentError>>
{
    [DataMember]
    public required Guid Id { get; set; }

    [DataMember]
    public required string Title { get; set; }

    [DataMember]
    public string Description { get; set; } = string.Empty;

    [DataMember]
    public required DateTime Date { get; set; }
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by FluentValidation")]
internal sealed class PutMomentRequestValidator : AbstractValidator<PutMomentRequest>
{
    public PutMomentRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(4000);

        RuleFor(x => x.Date)
            .NotEmpty();
    }
}

