using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.Timelines;

public class GetTimelineHandler : IRequestHandler<GetTimelineRequest, WrappedResult<GetTimelineResponse, GetTimelineError>>
{
    private readonly MomentDbContext _dbContext;

    public GetTimelineHandler(MomentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async ValueTask<WrappedResult<GetTimelineResponse, GetTimelineError>> Handle(GetTimelineRequest request,
        CancellationToken cancellationToken)
    {
        var timeline = await _dbContext.Timelines
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

        if (timeline == null)
        {
            return (GetTimelineError.TimelineNotFound, "Timeline not found");
        }

        return new GetTimelineResponse
        {
            Timeline = TimelineToViewModel(timeline)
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
            PrivacySetting = timeline.PrivacySetting,
            CreatedAt = timeline.CreatedAt
        };
    }
}
