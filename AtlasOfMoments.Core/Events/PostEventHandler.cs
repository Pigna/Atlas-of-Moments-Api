using System;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Models;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Events;

public class PostEventHandler : IRequestHandler<PostEventRequest, WrappedResult<PostEventResponse, PostEventError>>
{
    private readonly EventDbContext _eventDatabaseContext;

    public PostEventHandler(EventDbContext eventDatabaseContext)
    {
        _eventDatabaseContext = eventDatabaseContext;
    }

    public async ValueTask<WrappedResult<PostEventResponse, PostEventError>> Handle(PostEventRequest request,
        CancellationToken cancellationToken)
    {
        // Validate request
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return (PostEventError.TitleRequired, "Title is required");
        }

        // Create new event entity
        var @event = new Event
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            Date = request.Date,
        };

        // Add to database
        _eventDatabaseContext.Events.Add(@event);

        try
        {
            await _eventDatabaseContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            return (PostEventError.ErrorSavingEvent, "An error occurred while saving the event");
        }

        // Map to ViewModel
        var eventViewModel = EventToViewModel(@event);

        // Return response with ViewModel
        return new PostEventResponse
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
