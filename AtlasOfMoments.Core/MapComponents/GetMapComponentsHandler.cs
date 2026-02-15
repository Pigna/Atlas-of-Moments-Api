using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.MapComponents;

public class GetMapComponentsHandler : IRequestHandler<GetMapComponentsRequest,
    WrappedResult<GetMapComponentsResponse, GetMapComponentsError>>
{
    private readonly MomentDbContext _db;

    public GetMapComponentsHandler(MomentDbContext db)
    {
        _db = db;
    }

    public async ValueTask<WrappedResult<GetMapComponentsResponse, GetMapComponentsError>> Handle(GetMapComponentsRequest request,
        CancellationToken cancellationToken)
    {
        var mapComponents = await _db.MapComponents.AsNoTracking().ToListAsync(cancellationToken);

        var viewModels = new Collection<MapComponentViewModel>(mapComponents.ConvertAll(MapComponentToViewModel));

        return new GetMapComponentsResponse
        {
            MapComponents = viewModels
        };
    }

    private static MapComponentViewModel MapComponentToViewModel(MapComponent mc)
    {
        return new MapComponentViewModel
        {
            MapComponentId = mc.Id,
            UserId = mc.UserId,
            Name = mc.Name,
            MapType = mc.MapType,
            NestingLevel = mc.NestingLevel,
            CreatedAt = mc.CreatedAt
        };
    }
}
