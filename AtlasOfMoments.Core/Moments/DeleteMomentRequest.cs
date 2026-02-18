using System;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Moments;

public record DeleteMomentRequest : IRequest<WrappedResult<DeleteMomentResponse, DeleteMomentError>>
{
    public required Guid Id { get; set; }
}
