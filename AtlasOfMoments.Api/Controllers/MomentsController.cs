using System;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Core.Moments;
using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AtlasOfMoments.Api.Controllers;

[ApiController]
[Route("[controller]")]
[Consumes(MediaTypeNames.Application.Json)]
[Produces(MediaTypeNames.Application.Json)]
internal sealed class MomentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public MomentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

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
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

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
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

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
