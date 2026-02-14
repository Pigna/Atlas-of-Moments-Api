using System;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Core.Events;
using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AtlasOfMoments.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class EventsController : ControllerBase
{
    private readonly IMediator _mediator;

    public EventsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<Results<Ok<GetEventsResponse>, BadRequest<string>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var request = new GetEventsRequest();
        var result = await _mediator.Send(request, cancellationToken);

        return result.Match<Results<Ok<GetEventsResponse>, BadRequest<string>>>(success => TypedResults.Ok(success),
            error => error switch
            {
                GetEventsError.ErrorRetrievingEvents => TypedResults.BadRequest("An error occurred while processing the request."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    [HttpGet("{id:guid}")]
    public async Task<Results<Ok<GetEventResponse>, BadRequest<string>, NotFound>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var request = new GetEventRequest
        {
            Id = id
        };

        var result = await _mediator.Send(request, cancellationToken);

        return result.Match<Results<Ok<GetEventResponse>, BadRequest<string>, NotFound>>(success => TypedResults.Ok(success),
            error => error switch
            {
                GetEventError.EventNotFound => TypedResults.NotFound(),
                GetEventError.Error => TypedResults.BadRequest("An error occurred while processing the request."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    [HttpPost]
    public async Task<Results<Created<PostEventResponse>, BadRequest<string>>> CreateAsync([FromBody] PostEventRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(request, cancellationToken);

        return result.Match<Results<Created<PostEventResponse>, BadRequest<string>>>(
            success => TypedResults.Created($"/events/{success.Event.Id}", success),
            error => error switch
            {
                PostEventError.TitleRequired => TypedResults.BadRequest("Title is required."),
                PostEventError.ErrorSavingEvent => TypedResults.BadRequest("An error occurred while creating the event."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    [HttpPut("{id:guid}")]
    public async Task<Results<Ok<PutEventResponse>, BadRequest<string>, NotFound>> UpdateAsync(Guid id, [FromBody] PutEventRequest request,
        CancellationToken cancellationToken)
    {
        if (id != request.Id) return TypedResults.BadRequest("ID mismatch between route and request body.");

        var result = await _mediator.Send(request, cancellationToken);

        return result.Match<Results<Ok<PutEventResponse>, BadRequest<string>, NotFound>>(success => TypedResults.Ok(success),
            error => error switch
            {
                PutEventError.EventNotFound => TypedResults.NotFound(),
                PutEventError.TitleRequired => TypedResults.BadRequest("Title is required."),
                PutEventError.ErrorUpdatingEvent => TypedResults.BadRequest("An error occurred while updating the event."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    [HttpDelete("{id:guid}")]
    public async Task<Results<NoContent, BadRequest<string>, NotFound>> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var request = new DeleteEventRequest
        {
            Id = id
        };

        var result = await _mediator.Send(request, cancellationToken);

        return result.Match<Results<NoContent, BadRequest<string>, NotFound>>(success => TypedResults.NoContent(),
            error => error switch
            {
                DeleteEventError.EventNotFound => TypedResults.NotFound(),
                DeleteEventError.ErrorDeletingEvent => TypedResults.BadRequest("An error occurred while deleting the event."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }
}
