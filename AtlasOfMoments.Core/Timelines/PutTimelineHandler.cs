using System;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.Timelines;

public class PutTimelineHandler : IRequestHandler<PutTimelineRequest, WrappedResult<PutTimelineResponse, PutTimelineError>>
{
    private readonly MomentDbContext _dbContext;

    public PutTimelineHandler(MomentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async ValueTask<WrappedResult<PutTimelineResponse, PutTimelineError>> Handle(PutTimelineRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return (PutTimelineError.NameRequired, "Name is required");
        }

        var timeline = await _dbContext.Timelines.FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);
        if (timeline == null)
        {
            return (PutTimelineError.TimelineNotFound, "Timeline not found");
        }

        timeline.Name = request.Name;
        timeline.Description = request.Description;
        timeline.IsPrimary = request.IsPrimary;
        timeline.UpdatedAt = DateTime.UtcNow;
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            return (PutTimelineError.ErrorUpdatingTimeline, "An error occurred while updating the timeline");
        }

        return new PutTimelineResponse
        {
            Timeline = new TimelineViewModel
            {
                TimelineId = timeline.Id,
                UserId = timeline.UserId,
                Name = timeline.Name,
                Description = timeline.Description,
                IsPrimary = timeline.IsPrimary,
                PrivacySetting = timeline.PrivacySetting,
                CreatedAt = timeline.CreatedAt
            }
        };
    }
}
