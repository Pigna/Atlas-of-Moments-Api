using System;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Core.Users;
using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;

namespace AtlasOfMoments.Api.Controllers;

[ApiController]
[Route("[controller]")]
[Consumes(MediaTypeNames.Application.Json)]
[Produces(MediaTypeNames.Application.Json)]
internal sealed class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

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
