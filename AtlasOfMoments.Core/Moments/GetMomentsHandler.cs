using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.Moments;

public class GetMomentsHandler : IRequestHandler<GetMomentsRequest, WrappedResult<GetMomentsResponse, GetMomentsError>>
{
    private readonly MomentDbContext _momentDatabaseContext;

    public GetMomentsHandler(MomentDbContext momentDatabaseContext)
    {
        _momentDatabaseContext = momentDatabaseContext;
    }

    // Implementation will go here
    public async ValueTask<WrappedResult<GetMomentsResponse, GetMomentsError>> Handle(GetMomentsRequest request,
        CancellationToken cancellationToken)
    {
        // Get moments from database
        var moments = await _momentDatabaseContext.Moments.AsNoTracking().ToListAsync(cancellationToken);

        // Map to ViewModel
        var momentViewModels = new Collection<MomentViewModel>(moments.ConvertAll(MomentToViewModel));

        // Return response with ViewModel list
        return new GetMomentsResponse
        {
            Moments = momentViewModels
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
