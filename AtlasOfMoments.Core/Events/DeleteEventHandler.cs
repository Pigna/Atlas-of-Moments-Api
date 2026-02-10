using System;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.Events;

public class DeleteEventHandler : IRequestHandler<DeleteEventRequest, WrappedResult<DeleteEventResponse, DeleteEventError>>
{
    private readonly EventDbContext _eventDatabaseContext;

    public DeleteEventHandler(EventDbContext eventDatabaseContext)
    {
        _eventDatabaseContext = eventDatabaseContext;
    }

    public async ValueTask<WrappedResult<DeleteEventResponse, DeleteEventError>> Handle(DeleteEventRequest request, CancellationToken cancellationToken)
    {
        // Get existing event
        var @event = await _eventDatabaseContext.Events
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);
        
        if (@event == null)
        {
            return WrappedResult.Error<DeleteEventResponse, DeleteEventError>(DeleteEventError.EventNotFound);
        }

        // Remove event
        _eventDatabaseContext.Events.Remove(@event);

        // Save changes
        try
        {
            await _eventDatabaseContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            return WrappedResult.Error<DeleteEventResponse, DeleteEventError>(DeleteEventError.ErrorDeletingEvent);
        }
        
        // Return successful response
        return WrappedResult.Success<DeleteEventResponse, DeleteEventError>(new DeleteEventResponse
        {
            Success = true,
            DeletedEventId = @event.Id
        });
    }
}
