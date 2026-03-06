using System;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Core.Moments;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AtlasOfMoments.Api.Controllers;

/// <summary>
/// Controller for managing moments in the Atlas of Moments application. Provides endpoints for creating, retrieving, updating, and deleting moments.
/// </summary>
[Authorize]
[ApiController]
[Route("[controller]")]
[Consumes(MediaTypeNames.Application.Json)]
[Produces(MediaTypeNames.Application.Json)]
public sealed class MomentsController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="MomentsController"/> class.
    /// </summary>
    /// <param name="mediator">The mediator for handling requests</param>
    public MomentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Gets all moments.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns>List of <see cref="MomentViewModel"/></returns>
    /// <br/><br/><see cref="GetMomentsHandler"/>
    [HttpGet]
    public async Task<Results<Ok<GetMomentsResponse>, BadRequest<string>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var request = new GetMomentsRequest();
        var result = await _mediator.Send(request, cancellationToken);

        return result.Match<Results<Ok<GetMomentsResponse>, BadRequest<string>>>(success => TypedResults.Ok(success),
            error => error switch
            {
                GetMomentsError.ErrorRetrievingMoments => TypedResults.BadRequest("An error occurred while processing the request."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    /// <summary>
    /// Gets all moments for a specific timeline.
    /// </summary>
    /// <param name="timelineId">The unique identifier of the timeline</param>
    /// <param name="cancellationToken"></param>
    /// <returns>List of <see cref="MomentViewModel"/> for the timeline</returns>
    /// <br/><br/><see cref="GetMomentsByTimelineHandler"/>
    [HttpGet("timeline/{timelineId:guid}")]
    public async Task<Results<Ok<GetMomentsByTimelineResponse>, BadRequest<string>, NotFound>> GetByTimelineAsync(
        Guid timelineId,
        CancellationToken cancellationToken)
    {
        var request = new GetMomentsByTimelineRequest
        {
            TimelineId = timelineId
        };

        var result = await _mediator.Send(request, cancellationToken).ConfigureAwait(false);

        return result.Match<Results<Ok<GetMomentsByTimelineResponse>, BadRequest<string>, NotFound>>(
            success => TypedResults.Ok(success),
            error => error switch
            {
                GetMomentsByTimelineError.TimelineNotFound => TypedResults.NotFound(),
                GetMomentsByTimelineError.ErrorRetrievingMoments => TypedResults.BadRequest("An error occurred while processing the request."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    /// <summary>
    /// Gets a specific moment by ID.
    /// </summary>
    /// <param name="id">The unique identifier of the moment</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The <see cref="MomentViewModel"/> with the specified ID</returns>
    /// <br/><br/><see cref="GetMomentHandler"/>
    [HttpGet("{id:guid}")]
    public async Task<Results<Ok<GetMomentResponse>, BadRequest<string>, NotFound>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var request = new GetMomentRequest
        {
            Id = id
        };

        var result = await _mediator.Send(request, cancellationToken);

        return result.Match<Results<Ok<GetMomentResponse>, BadRequest<string>, NotFound>>(success => TypedResults.Ok(success),
            error => error switch
            {
                GetMomentError.MomentNotFound => TypedResults.NotFound(),
                GetMomentError.Error => TypedResults.BadRequest("An error occurred while processing the request."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    /// <summary>
    /// Creates a new moment.
    /// </summary>
    /// <param name="request">The moment data to create</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The newly created <see cref="MomentViewModel"/></returns>
    /// <br/><br/><see cref="PostMomentHandler"/>
    [HttpPost]
    public async Task<Results<Created<PostMomentResponse>, BadRequest<string>>> CreateAsync([FromBody] PostMomentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(request, cancellationToken);

        return result.Match<Results<Created<PostMomentResponse>, BadRequest<string>>>(
            success => TypedResults.Created($"/moments/{success.Moment.Id}", success),
            error => error switch
            {
                PostMomentError.TitleRequired => TypedResults.BadRequest("Title is required."),
                PostMomentError.ErrorSavingMoment => TypedResults.BadRequest("An error occurred while creating the moment."),
                PostMomentError.TimelineNotFound => TypedResults.BadRequest("Timeline not found."),
                PostMomentError.TimelineAccessDenied => TypedResults.BadRequest("Access denied to timeline."),
                PostMomentError.ActorNotFound => TypedResults.BadRequest("One or more actors not found."),
                PostMomentError.TagNotFound => TypedResults.BadRequest("One or more tags not found."),
                PostMomentError.MomentTypeNotFound => TypedResults.BadRequest("Moment type not found."),
                PostMomentError.InvalidMediaType => TypedResults.BadRequest("Invalid media type."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    /// <summary>
    /// Updates an existing moment.
    /// </summary>
    /// <param name="id">The unique identifier of the moment to update</param>
    /// <param name="request">The updated moment data</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The updated <see cref="MomentViewModel"/></returns>
    /// <br/><br/><see cref="PutMomentHandler"/>
    [HttpPut("{id:guid}")]
    public async Task<Results<Ok<PutMomentResponse>, BadRequest<string>, NotFound>> UpdateAsync(Guid id,
        [FromBody] PutMomentRequest request,
        CancellationToken cancellationToken)
    {
        if (id != request.Id)
        {
            return TypedResults.BadRequest("ID mismatch between route and request body.");
        }

        var result = await _mediator.Send(request, cancellationToken);

        return result.Match<Results<Ok<PutMomentResponse>, BadRequest<string>, NotFound>>(success => TypedResults.Ok(success),
            error => error switch
            {
                PutMomentError.MomentNotFound => TypedResults.NotFound(),
                PutMomentError.TitleRequired => TypedResults.BadRequest("Title is required."),
                PutMomentError.ErrorUpdatingMoment => TypedResults.BadRequest("An error occurred while updating the moment."),
                PutMomentError.ActorNotFound => TypedResults.BadRequest("One or more actors not found."),
                PutMomentError.TagNotFound => TypedResults.BadRequest("One or more tags not found."),
                PutMomentError.MomentTypeNotFound => TypedResults.BadRequest("Moment type not found."),
                PutMomentError.InvalidMediaType => TypedResults.BadRequest("Invalid media type."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    /// <summary>
    /// Deletes a moment.
    /// </summary>
    /// <param name="id">The unique identifier of the moment to delete</param>
    /// <param name="cancellationToken"></param>
    /// <returns>No content on successful deletion</returns>
    /// <br/><br/><see cref="DeleteMomentHandler"/>
    [HttpDelete("{id:guid}")]
    public async Task<Results<NoContent, BadRequest<string>, NotFound>> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var request = new DeleteMomentRequest
        {
            Id = id
        };

        var result = await _mediator.Send(request, cancellationToken);

        return result.Match<Results<NoContent, BadRequest<string>, NotFound>>(_ => TypedResults.NoContent(),
            error => error switch
            {
                DeleteMomentError.MomentNotFound => TypedResults.NotFound(),
                DeleteMomentError.ErrorDeletingMoment => TypedResults.BadRequest("An error occurred while deleting the moment."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }
}
