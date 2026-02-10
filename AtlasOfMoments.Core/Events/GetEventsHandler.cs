using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.Events;

public class GetEventsHandler : IRequestHandler<GetEventsRequest, WrappedResult<GetEventsResponse, GetEventsError>>
{
    private readonly EventDbContext _eventDatabaseContext;

    public GetEventsHandler(EventDbContext eventDatabaseContext)
    {
        _eventDatabaseContext = eventDatabaseContext;
    }

    // Implementation will go here
    public async ValueTask<WrappedResult<GetEventsResponse, GetEventsError>> Handle(GetEventsRequest request, CancellationToken cancellationToken)
    {
        // Get events from database
        var events = await _eventDatabaseContext.Events.AsNoTracking().ToListAsync(cancellationToken);
        
        // Check if result is correct
        if (events == null)
        {
            // Handle error
            return WrappedResult.Error<GetEventsResponse, GetEventsError>(GetEventsError.ErrorRetrievingEvents);
        }

        // Map to ViewModel
        var eventViewModels = new Collection<EventViewModel>(events.Select(EventToViewModel).ToList());
        
        // Return response with ViewModel list
        return WrappedResult.Success<GetEventsResponse, GetEventsError>(new GetEventsResponse
        {
            Events = eventViewModels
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