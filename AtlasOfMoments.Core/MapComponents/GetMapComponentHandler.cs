using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.MapComponents;

public class GetMapComponentHandler : IRequestHandler<GetMapComponentRequest, WrappedResult<GetMapComponentResponse, GetMapComponentError>>
{
    private readonly MomentDbContext _dbContext;

    public GetMapComponentHandler(MomentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async ValueTask<WrappedResult<GetMapComponentResponse, GetMapComponentError>> Handle(GetMapComponentRequest request,
        CancellationToken cancellationToken)
    {
        var mc = await _dbContext.MapComponents
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);

        if (mc == null)
        {
            return (GetMapComponentError.MapComponentNotFound, "MapComponent not found");
        }

        return new GetMapComponentResponse
        {
            MapComponent = new MapComponentViewModel
            {
                MapComponentId = mc.Id,
                UserId = mc.UserId,
                Name = mc.Name,
                MapType = mc.MapType,
                NestingLevel = mc.NestingLevel,
                CreatedAt = mc.CreatedAt
            }
        };
    }
}
