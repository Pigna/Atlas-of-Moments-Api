using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using FluentValidation;
using Mediator;
using ResultWrapper;
using Sieve.Models;

namespace AtlasOfMoments.Core.Feed;

[DataContract]
public record GetFeedRequest : IRequest<WrappedResult<GetFeedResponse, GetFeedError>>
{
    [DataMember]
    public string? MapName { get; set; }

    [DataMember]
    public SieveModel Sieve { get; set; } = new();
}

[SuppressMessage("Microsoft.Performance", "CA1812: Avoid uninstantiated internal classes", Justification = "Used by FluentValidation")]
internal sealed class GetFeedRequestValidator : AbstractValidator<GetFeedRequest>
{
    public GetFeedRequestValidator()
    {
        RuleFor(x => x.Sieve.Page)
            .GreaterThan(0)
            .When(x => x.Sieve.Page.HasValue)
            .WithMessage("Page must be greater than 0");

        RuleFor(x => x.Sieve.PageSize)
            .GreaterThan(0)
            .LessThanOrEqualTo(100)
            .When(x => x.Sieve.PageSize.HasValue)
            .WithMessage("PageSize must be between 1 and 100");

        RuleFor(x => x.MapName)
            .MaximumLength(200);
    }
}

