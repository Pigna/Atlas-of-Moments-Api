using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.Events;

public class GetEventHandler : IRequestHandler<GetEventRequest, WrappedResult<GetEventResponse, GetEventError>>
{
    private readonly EventDbContext _eventDatabaseContext;

    public GetEventHandler(EventDbContext eventDatabaseContext)
    {
        _eventDatabaseContext = eventDatabaseContext;
    }

    public async ValueTask<WrappedResult<GetEventResponse, GetEventError>> Handle(GetEventRequest request, CancellationToken cancellationToken)
    {
        // Get event from database
        var @event = await _eventDatabaseContext.Events
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);
        
        // Check if event exists
        if (@event == null)
        {
            return WrappedResult.Error<GetEventResponse, GetEventError>(GetEventError.EventNotFound);
        }

        // Map to ViewModel
        var eventViewModel = EventToViewModel(@event);
        
        // Return response with ViewModel
        return WrappedResult.Success<GetEventResponse, GetEventError>(new GetEventResponse
        {
            Event = eventViewModel
        });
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
