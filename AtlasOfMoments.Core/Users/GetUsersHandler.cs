using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.Users;

public class GetUsersHandler : IRequestHandler<GetUsersRequest, WrappedResult<GetUsersResponse, GetUsersError>>
{
    private readonly MomentDbContext _db;

    public GetUsersHandler(MomentDbContext db)
    {
        _db = db;
    }

    public async ValueTask<WrappedResult<GetUsersResponse, GetUsersError>> Handle(GetUsersRequest request,
        CancellationToken cancellationToken)
    {
        var users = await _db.Users.AsNoTracking().ToListAsync(cancellationToken);

        var userViewModels = new Collection<UserViewModel>(users.ConvertAll(UserToViewModel));

        return new GetUsersResponse
        {
            Users = userViewModels
        };
    }

    private static UserViewModel UserToViewModel(User user)
    {
        return new UserViewModel
        {
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email,
            OAuthProvider = user.OAuthProvider,
            ProfilePictureUrl = user.ProfilePictureUrl,
            CreatedAt = user.CreatedAt
        };
    }
}
