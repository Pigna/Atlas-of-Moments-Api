using System;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.Events;

public class PutEventHandler : IRequestHandler<PutEventRequest, WrappedResult<PutEventResponse, PutEventError>>
{
    private readonly EventDbContext _eventDatabaseContext;

    public PutEventHandler(EventDbContext eventDatabaseContext)
    {
        _eventDatabaseContext = eventDatabaseContext;
    }

    public async ValueTask<WrappedResult<PutEventResponse, PutEventError>> Handle(PutEventRequest request,
        CancellationToken cancellationToken)
    {
        // Validate request
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return (PutEventError.TitleRequired, "Title is required");
        }

        // Get existing event
        var @event = await _eventDatabaseContext.Events
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

        if (@event == null)
        {
            return (PutEventError.EventNotFound, "Event not found");
        }

        // Update event properties
        @event.Title = request.Title;
        @event.Description = request.Description;
        @event.Date = request.Date;

        // Save changes
        try
        {
            await _eventDatabaseContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            return (PutEventError.ErrorUpdatingEvent, "An error occurred while updating the event");
        }

        // Map to ViewModel
        var eventViewModel = EventToViewModel(@event);

        // Return response with ViewModel
        return new PutEventResponse
        {
            Event = eventViewModel
        };
    }

    private static EventViewModel EventToViewModel(Event @event)
    {
        return new EventViewModel
        {
            Id = @event.Id,
            Title = @event.Title,
            Description = @event.Description,
            Date = @event.Date,
        };
    }
}
