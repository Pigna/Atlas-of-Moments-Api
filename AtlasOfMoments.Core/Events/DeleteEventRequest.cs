using System;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Events;

public class DeleteEventRequest : IRequest<WrappedResult<DeleteEventResponse, DeleteEventError>>
{
    public required Guid Id { get; set; }
}
