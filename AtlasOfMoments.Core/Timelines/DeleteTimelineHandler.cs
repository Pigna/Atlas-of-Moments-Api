using System;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.Timelines;

public class DeleteTimelineHandler : IRequestHandler<DeleteTimelineRequest, WrappedResult<DeleteTimelineResponse, DeleteTimelineError>>
{
    private readonly MomentDbContext _dbContext;

    public DeleteTimelineHandler(MomentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async ValueTask<WrappedResult<DeleteTimelineResponse, DeleteTimelineError>> Handle(DeleteTimelineRequest request,
        CancellationToken cancellationToken)
    {
        var timeline = await _dbContext.Timelines.FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);
        if (timeline == null)
        {
            return (DeleteTimelineError.TimelineNotFound, "Timeline not found");
        }

        _dbContext.Timelines.Remove(timeline);
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            return (DeleteTimelineError.ErrorDeletingTimeline, "An error occurred while deleting the timeline");
        }

        return new DeleteTimelineResponse
        {
            Success = true,
            DeletedTimelineId = timeline.Id
        };
    }
}
