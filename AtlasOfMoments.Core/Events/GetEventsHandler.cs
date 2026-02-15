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
    public async ValueTask<WrappedResult<GetEventsResponse, GetEventsError>> Handle(GetEventsRequest request,
        CancellationToken cancellationToken)
    {
        // Get events from database
        var events = await _eventDatabaseContext.Events.AsNoTracking().ToListAsync(cancellationToken);

        // Map to ViewModel
        var eventViewModels = new Collection<EventViewModel>(events.ConvertAll(EventToViewModel));

        // Return response with ViewModel list
        return new GetEventsResponse
        {
            Events = eventViewModels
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
