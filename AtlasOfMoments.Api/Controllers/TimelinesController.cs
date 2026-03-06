﻿using System;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Core.Timelines;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AtlasOfMoments.Api.Controllers;

/// <summary>
/// Controller for managing timelines in the Atlas of Moments application. Provides endpoints for creating, retrieving, updating, and deleting timelines.
/// </summary>
[Authorize]
[ApiController]
[Route("[controller]")]
[Consumes(MediaTypeNames.Application.Json)]
[Produces(MediaTypeNames.Application.Json)]
public sealed class TimelinesController : ControllerBase
{
    private readonly IMediator _mediator;

    /// <summary>
    /// Initializes a new instance of the <see cref="TimelinesController"/> class.
    /// </summary>
    /// <param name="mediator">The mediator for handling requests</param>
    public TimelinesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Gets all timelines.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns>List of <see cref="TimelineViewModel"/></returns>
    /// <br/><br/><see cref="GetTimelinesHandler"/>
    [HttpGet]
    public async Task<Results<Ok<GetTimelinesResponse>, BadRequest<string>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var request = new GetTimelinesRequest();
        var result = await _mediator.Send(request, cancellationToken);
        return result.Match<Results<Ok<GetTimelinesResponse>, BadRequest<string>>>(success => TypedResults.Ok(success),
            error => error switch
            {
                GetTimelinesError.ErrorRetrievingTimelines => TypedResults.BadRequest("An error occurred while retrieving timelines."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    /// <summary>
    /// Gets a specific timeline by ID.
    /// </summary>
    /// <param name="id">The unique identifier of the timeline</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The <see cref="TimelineViewModel"/> with the specified ID</returns>
    /// <br/><br/><see cref="GetTimelineHandler"/>
    [HttpGet("{id:guid}")]
    public async Task<Results<Ok<GetTimelineResponse>, BadRequest<string>, NotFound>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var request = new GetTimelineRequest
        {
            Id = id
        };

        var result = await _mediator.Send(request, cancellationToken);
        return result.Match<Results<Ok<GetTimelineResponse>, BadRequest<string>, NotFound>>(success => TypedResults.Ok(success),
            error => error switch
            {
                GetTimelineError.TimelineNotFound => TypedResults.NotFound(),
                GetTimelineError.Error => TypedResults.BadRequest("An error occurred while processing the request."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    /// <summary>
    /// Creates a new timeline.
    /// </summary>
    /// <param name="request">The timeline data to create</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The newly created <see cref="TimelineViewModel"/></returns>
    /// <br/><br/><see cref="PostTimelineHandler"/>
    [HttpPost]
    public async Task<Results<Created<PostTimelineResponse>, BadRequest<string>>> CreateAsync([FromBody] PostTimelineRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(request, cancellationToken);
        return result.Match<Results<Created<PostTimelineResponse>, BadRequest<string>>>(
            success => TypedResults.Created($"/timelines/{success.Timeline.TimelineId}", success),
            error => error switch
            {
                PostTimelineError.NameRequired => TypedResults.BadRequest("Name is required."),
                PostTimelineError.ErrorSavingTimeline => TypedResults.BadRequest("An error occurred while creating the timeline."),
                PostTimelineError.MapComponentNotFound => TypedResults.BadRequest("Map component not found."),
                PostTimelineError.MapComponentMustBeWorld => TypedResults.BadRequest("Timeline must be linked to a World-level map component."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    /// <summary>
    /// Updates an existing timeline.
    /// </summary>
    /// <param name="id">The unique identifier of the timeline to update</param>
    /// <param name="request">The updated timeline data</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The updated <see cref="TimelineViewModel"/></returns>
    /// <br/><br/><see cref="PutTimelineHandler"/>
    [HttpPut("{id:guid}")]
    public async Task<Results<Ok<PutTimelineResponse>, BadRequest<string>, NotFound>> UpdateAsync(Guid id,
        [FromBody] PutTimelineRequest request,
        CancellationToken cancellationToken)
    {
        if (id != request.Id)
        {
            return TypedResults.BadRequest("ID mismatch between route and request body.");
        }

        var result = await _mediator.Send(request, cancellationToken);
        return result.Match<Results<Ok<PutTimelineResponse>, BadRequest<string>, NotFound>>(success => TypedResults.Ok(success),
            error => error switch
            {
                PutTimelineError.TimelineNotFound => TypedResults.NotFound(),
                PutTimelineError.NameRequired => TypedResults.BadRequest("Name is required."),
                PutTimelineError.ErrorUpdatingTimeline => TypedResults.BadRequest("An error occurred while updating the timeline."),
                PutTimelineError.MapComponentNotFound => TypedResults.BadRequest("Map component not found."),
                PutTimelineError.MapComponentMustBeWorld => TypedResults.BadRequest("Timeline must be linked to a World-level map component."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    /// <summary>
    /// Deletes a timeline.
    /// </summary>
    /// <param name="id">The unique identifier of the timeline to delete</param>
    /// <param name="cancellationToken"></param>
    /// <returns>No content on successful deletion</returns>
    /// <br/><br/><see cref="DeleteTimelineHandler"/>
    [HttpDelete("{id:guid}")]
    public async Task<Results<NoContent, BadRequest<string>, NotFound>> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var request = new DeleteTimelineRequest
        {
            Id = id
        };

        var result = await _mediator.Send(request, cancellationToken);
        return result.Match<Results<NoContent, BadRequest<string>, NotFound>>(_ => TypedResults.NoContent(),
            error => error switch
            {
                DeleteTimelineError.TimelineNotFound => TypedResults.NotFound(),
                DeleteTimelineError.ErrorDeletingTimeline => TypedResults.BadRequest("An error occurred while deleting the timeline."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }
}
