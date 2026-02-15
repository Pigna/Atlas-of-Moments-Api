using System;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.Moments;

public class PutMomentHandler : IRequestHandler<PutMomentRequest, WrappedResult<PutMomentResponse, PutMomentError>>
{
    private readonly MomentDbContext _momentDatabaseContext;

    public PutMomentHandler(MomentDbContext momentDatabaseContext)
    {
        _momentDatabaseContext = momentDatabaseContext;
    }

    public async ValueTask<WrappedResult<PutMomentResponse, PutMomentError>> Handle(PutMomentRequest request,
        CancellationToken cancellationToken)
    {
        // Validate request
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return (PutMomentError.TitleRequired, "Title is required");
        }

        // Get existing Moment
        var moment = await _momentDatabaseContext.Moments
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

        if (moment == null)
        {
            return (PutMomentError.MomentNotFound, "Moment not found");
        }

        // Update Moment properties
        moment.Title = request.Title;
        moment.Description = request.Description;
        moment.DateTime = request.Date;

        // Save changes
        try
        {
            await _momentDatabaseContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            return (PutMomentError.ErrorUpdatingMoment, "An error occurred while updating the Moment");
        }

        // Map to ViewModel
        var MomentViewModel = MomentToViewModel(moment);

        // Return response with ViewModel
        return new PutMomentResponse
        {
            Moment = MomentViewModel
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
