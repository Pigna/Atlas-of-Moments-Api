using System;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Core.Timelines;
using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AtlasOfMoments.Api.Controllers;

[ApiController]
[Route("[controller]")]
[Consumes(MediaTypeNames.Application.Json)]
[Produces(MediaTypeNames.Application.Json)]
internal sealed class TimelinesController : ControllerBase
{
    private readonly IMediator _mediator;

    public TimelinesController(IMediator mediator)
    {
        _mediator = mediator;
    }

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
                PostTimelineError.UserIdRequired => TypedResults.BadRequest("UserId is required."),
                PostTimelineError.ErrorSavingTimeline => TypedResults.BadRequest("An error occurred while creating the timeline."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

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
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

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
