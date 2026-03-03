using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.Users;

public class GetUserHandler : IRequestHandler<GetUserRequest, WrappedResult<GetUserResponse, GetUserError>>
{
    private readonly MomentDbContext _dbContext;

    public GetUserHandler(MomentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async ValueTask<WrappedResult<GetUserResponse, GetUserError>> Handle(GetUserRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

        if (user == null)
        {
            return (GetUserError.UserNotFound, "User not found");
        }

        return new GetUserResponse
        {
            User = MapToViewModel(user)
        };
    }

    private static UserViewModel MapToViewModel(User user)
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
