using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Core.Moments;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.Moments;

public class GetMomentHandler : IRequestHandler<GetMomentRequest, WrappedResult<GetMomentResponse, GetMomentError>>
{
    private readonly MomentDbContext _momentDatabaseContext;

    public GetMomentHandler(MomentDbContext momentDatabaseContext)
    {
        _momentDatabaseContext = momentDatabaseContext;
    }

    public async ValueTask<WrappedResult<GetMomentResponse, GetMomentError>> Handle(GetMomentRequest request,
        CancellationToken cancellationToken)
    {
        // Get Moment from database
        var moment = await _momentDatabaseContext.Moments
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

        // Check if Moment exists
        if (moment == null)
        {
            return (GetMomentError.MomentNotFound, "Moment not found");
        }

        // Map to ViewModel
        var momentViewModel = MomentToViewModel(moment);

        // Return response with ViewModel
        return new GetMomentResponse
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
