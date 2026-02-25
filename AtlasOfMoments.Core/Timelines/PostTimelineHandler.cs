using System;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Models;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Timelines;

public class PostTimelineHandler : IRequestHandler<PostTimelineRequest, WrappedResult<PostTimelineResponse, PostTimelineError>>
{
    private readonly MomentDbContext _dbContext;

    public PostTimelineHandler(MomentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async ValueTask<WrappedResult<PostTimelineResponse, PostTimelineError>> Handle(PostTimelineRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return (PostTimelineError.NameRequired, "Name is required");
        }

        if (request.UserId == Guid.Empty)
        {
            return (PostTimelineError.UserIdRequired, "UserId is required");
        }

        var timeline = new Timeline
        {
            Id = Guid.NewGuid(),
            UserId = request.UserId,
            Name = request.Name,
            Description = request.Description,
            IsPrimary = request.IsPrimary,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _dbContext.Timelines.Add(timeline);
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            return (PostTimelineError.ErrorSavingTimeline, "An error occurred while saving the timeline");
        }

        return new PostTimelineResponse
        {
            Timeline = new TimelineViewModel
            {
                TimelineId = timeline.Id,
                UserId = timeline.UserId,
                Name = timeline.Name,
                Description = timeline.Description,
                IsPrimary = timeline.IsPrimary,
                CreatedAt = timeline.CreatedAt
            }
        };
    }
}
