using System;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Models;
using Mediator;
using ResultWrapper;

namespace AtlasOfMoments.Core.Moments;

public class PostMomentHandler : IRequestHandler<PostMomentRequest, WrappedResult<PostMomentResponse, PostMomentError>>
{
    private readonly MomentDbContext _momentDatabaseContext;

    public PostMomentHandler(MomentDbContext momentDatabaseContext)
    {
        _momentDatabaseContext = momentDatabaseContext;
    }

    public async ValueTask<WrappedResult<PostMomentResponse, PostMomentError>> Handle(PostMomentRequest request,
        CancellationToken cancellationToken)
    {
        // Validate request
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return (PostMomentError.TitleRequired, "Title is required");
        }

        // Create new Moment entity
        var moment = new Moment
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            DateTime = request.DateTime,
        };

        // Add to database
        _momentDatabaseContext.Moments.Add(moment);

        try
        {
            await _momentDatabaseContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            return (PostMomentError.ErrorSavingMoment, "An error occurred while saving the Moment");
        }

        // Map to ViewModel
        var momentViewModel = MomentToViewModel(moment);

        // Return response with ViewModel
        return new PostMomentResponse
        {
            Moment = momentViewModel
        };
    }

    private static MomentViewModel MomentToViewModel(Moment moment)
    {
        return new MomentViewModel
        {
            Id = moment.Id,
            Title = moment.Title,
            Description = moment.Description,
            DateTime = moment.DateTime,
        };
    }
}
