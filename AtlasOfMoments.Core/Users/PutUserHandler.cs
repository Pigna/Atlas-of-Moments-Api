using System;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Database.Context;
using AtlasOfMoments.Database.Models;
using Mediator;
using Microsoft.EntityFrameworkCore;
using ResultWrapper;

namespace AtlasOfMoments.Core.Users;

public class PutUserHandler : IRequestHandler<PutUserRequest, WrappedResult<PutUserResponse, PutUserError>>
{
    private readonly MomentDbContext _dbContext;

    public PutUserHandler(MomentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async ValueTask<WrappedResult<PutUserResponse, PutUserError>> Handle(PutUserRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Username))
        {
            return (PutUserError.UsernameRequired, "Username is required");
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return (PutUserError.EmailRequired, "Email is required");
        }

        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == request.Id, cancellationToken);

        if (user == null)
        {
            return (PutUserError.UserNotFound, "User not found");
        }

        user.Username = request.Username;
        user.Email = request.Email;
        user.OAuthProvider = request.OAuthProvider;
        user.OAuthProviderId = request.OAuthProviderId;
        user.ProfilePictureUrl = request.ProfilePictureUrl;
        user.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception)
        {
            return (PutUserError.ErrorUpdatingUser, "An error occurred while updating the user");
        }

        return new PutUserResponse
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
