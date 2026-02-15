using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.Timelines;

public class GetTimelinesHandler : IRequestHandler<GetTimelinesRequest, WrappedResult<GetTimelinesResponse, GetTimelinesError>>
{
    private readonly MomentDbContext _db;

    public GetTimelinesHandler(MomentDbContext db)
    {
        _db = db;
    }

    public async ValueTask<WrappedResult<GetTimelinesResponse, GetTimelinesError>> Handle(GetTimelinesRequest request,
        CancellationToken cancellationToken)
    {
        var timelines = await _db.Timelines.AsNoTracking().ToListAsync(cancellationToken);
        var timelineViewModels = new Collection<TimelineViewModel>(timelines.ConvertAll(TimelineToViewModel));
        return new GetTimelinesResponse
        {
            Timelines = timelineViewModels
        };
    }

    private static TimelineViewModel TimelineToViewModel(Timeline timeline)
    {
        return new TimelineViewModel
        {
            TimelineId = timeline.Id,
            UserId = timeline.UserId,
            Name = timeline.Name,
            Description = timeline.Description,
            IsPrimary = timeline.IsPrimary,
            CreatedAt = timeline.CreatedAt
        };
    }
}
