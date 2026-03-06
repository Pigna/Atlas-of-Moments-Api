using System;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Core.Users;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AtlasOfMoments.Api.Controllers;

/// <summary>
/// Controller for managing users in the Atlas of Moments application. Provides endpoints for creating, retrieving, updating, and deleting users.
/// </summary>
[Authorize]
[ApiController]
[Route("[controller]")]
[Consumes(MediaTypeNames.Application.Json)]
[Produces(MediaTypeNames.Application.Json)]
public sealed class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="UsersController"/> class.
    /// </summary>
    /// <param name="mediator">The mediator for handling requests</param>
    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Gets all users.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns>List of <see cref="UserViewModel"/></returns>
    /// <br/><br/><see cref="GetUsersHandler"/>
    [HttpGet]
    public async Task<Results<Ok<GetUsersResponse>, BadRequest<string>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var request = new GetUsersRequest();
        var result = await _mediator.Send(request, cancellationToken);
        return result.Match<Results<Ok<GetUsersResponse>, BadRequest<string>>>(success => TypedResults.Ok(success),
            error => error switch
            {
                GetUsersError.ErrorRetrievingUsers => TypedResults.BadRequest("An error occurred while retrieving users."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    /// <summary>
    /// Gets a specific user by ID.
    /// </summary>
    /// <param name="id">The unique identifier of the user</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The <see cref="UserViewModel"/> with the specified ID</returns>
    /// <br/><br/><see cref="GetUserHandler"/>
    [HttpGet("{id:guid}")]
    public async Task<Results<Ok<GetUserResponse>, BadRequest<string>, NotFound>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var request = new GetUserRequest
        {
            Id = id
        };

        var result = await _mediator.Send(request, cancellationToken);
        return result.Match<Results<Ok<GetUserResponse>, BadRequest<string>, NotFound>>(success => TypedResults.Ok(success),
            error => error switch
            {
                GetUserError.UserNotFound => TypedResults.NotFound(),
                GetUserError.Error => TypedResults.BadRequest("An error occurred while processing the request."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    /// <summary>
    /// Creates a new user.
    /// </summary>
    /// <param name="request">The user data to create</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The newly created <see cref="UserViewModel"/></returns>
    /// <br/><br/><see cref="PostUserHandler"/>
    [HttpPost]
    public async Task<Results<Created<PostUserResponse>, BadRequest<string>>> CreateAsync([FromBody] PostUserRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(request, cancellationToken);
        return result.Match<Results<Created<PostUserResponse>, BadRequest<string>>>(
            success => TypedResults.Created($"/users/{success.User.UserId}", success),
            error => error switch
            {
                PostUserError.UsernameRequired => TypedResults.BadRequest("Username is required."),
                PostUserError.EmailRequired => TypedResults.BadRequest("Email is required."),
                PostUserError.ErrorSavingUser => TypedResults.BadRequest("An error occurred while creating the user."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    /// <summary>
    /// Updates an existing user.
    /// </summary>
    /// <param name="id">The unique identifier of the user to update</param>
    /// <param name="request">The updated user data</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The updated <see cref="UserViewModel"/></returns>
    /// <br/><br/><see cref="PutUserHandler"/>
    [HttpPut("{id:guid}")]
    public async Task<Results<Ok<PutUserResponse>, BadRequest<string>, NotFound>> UpdateAsync(Guid id, [FromBody] PutUserRequest request,
        CancellationToken cancellationToken)
    {
        if (id != request.Id)
        {
            return TypedResults.BadRequest("ID mismatch between route and request body.");
        }

        var result = await _mediator.Send(request, cancellationToken);
        return result.Match<Results<Ok<PutUserResponse>, BadRequest<string>, NotFound>>(success => TypedResults.Ok(success),
            error => error switch
            {
                PutUserError.UserNotFound => TypedResults.NotFound(),
                PutUserError.UsernameRequired => TypedResults.BadRequest("Username is required."),
                PutUserError.EmailRequired => TypedResults.BadRequest("Email is required."),
                PutUserError.ErrorUpdatingUser => TypedResults.BadRequest("An error occurred while updating the user."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    /// <summary>
    /// Deletes a user.
    /// </summary>
    /// <param name="id">The unique identifier of the user to delete</param>
    /// <param name="cancellationToken"></param>
    /// <returns>No content on successful deletion</returns>
    /// <br/><br/><see cref="DeleteUserHandler"/>
    [HttpDelete("{id:guid}")]
    public async Task<Results<NoContent, BadRequest<string>, NotFound>> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var request = new DeleteUserRequest
        {
            Id = id
        };

        var result = await _mediator.Send(request, cancellationToken);
        return result.Match<Results<NoContent, BadRequest<string>, NotFound>>(_ => TypedResults.NoContent(),
            error => error switch
            {
                DeleteUserError.UserNotFound => TypedResults.NotFound(),
                DeleteUserError.ErrorDeletingUser => TypedResults.BadRequest("An error occurred while deleting the user."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }
}
