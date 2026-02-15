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

    public async ValueTask<WrappedResult<GetEventResponse, GetEventError>> Handle(GetEventRequest request,
        CancellationToken cancellationToken)
    {
        // Get event from database
        var @event = await _eventDatabaseContext.Events
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

        // Check if event exists
        if (@event == null)
        {
            return (GetEventError.EventNotFound, "Moment not found");
        }

        // Map to ViewModel
        var eventViewModel = EventToViewModel(@event);

        // Return response with ViewModel
        return new GetEventResponse
        {
            Event = eventViewModel
        };
    }

    private static EventViewModel EventToViewModel(Moment moment)
    {
        return new EventViewModel
        {
            Id = moment.Id,
            Title = moment.Title,
            Description = moment.Description,
            DateTime = moment.DateTime,
        };
    }
}
