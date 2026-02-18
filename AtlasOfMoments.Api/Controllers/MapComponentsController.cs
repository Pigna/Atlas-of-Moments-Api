using System;
using System.Net.Mime;
using System.Threading;
using System.Threading.Tasks;
using AtlasOfMoments.Core.MapComponents;
using Mediator;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AtlasOfMoments.Api.Controllers;

[ApiController]
[Route("[controller]")]
[Consumes(MediaTypeNames.Application.Json)]
[Produces(MediaTypeNames.Application.Json)]
internal sealed class MapComponentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public MapComponentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<Results<Ok<GetMapComponentsResponse>, BadRequest<string>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var request = new GetMapComponentsRequest();
        var result = await _mediator.Send(request, cancellationToken);
        return result.Match<Results<Ok<GetMapComponentsResponse>, BadRequest<string>>>(
            success => TypedResults.Ok(success),
            error => error switch
            {
                GetMapComponentsError.ErrorRetrievingMapComponents => TypedResults.BadRequest(
                    "An error occurred while retrieving map components."
                ),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    [HttpGet("{id:guid}")]
    public async Task<Results<Ok<GetMapComponentResponse>, BadRequest<string>, NotFound>> GetAsync(Guid id,
        CancellationToken cancellationToken)
    {
        var request = new GetMapComponentRequest
        {
            Id = id
        };

        var result = await _mediator.Send(request, cancellationToken);
        return result.Match<Results<Ok<GetMapComponentResponse>, BadRequest<string>, NotFound>>(
            success => TypedResults.Ok(success),
            error => error switch
            {
                GetMapComponentError.MapComponentNotFound => TypedResults.NotFound(),
                GetMapComponentError.Error => TypedResults.BadRequest("An error occurred while processing the request."),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    [HttpPost]
    public async Task<Results<Created<PostMapComponentResponse>, BadRequest<string>>> CreateAsync(
        [FromBody] PostMapComponentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(request, cancellationToken);
        return result.Match<Results<Created<PostMapComponentResponse>, BadRequest<string>>>(
            success => TypedResults.Created($"/map-components/{success.MapComponent.MapComponentId}", success),
            error => error switch
            {
                PostMapComponentError.NameRequired => TypedResults.BadRequest("Name is required."),
                PostMapComponentError.UserIdRequired => TypedResults.BadRequest("UserId is required."),
                PostMapComponentError.ErrorSavingMapComponent => TypedResults.BadRequest(
                    "An error occurred while creating the map component."
                ),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    [HttpPut("{id:guid}")]
    public async Task<Results<Ok<PutMapComponentResponse>, BadRequest<string>, NotFound>> UpdateAsync(Guid id,
        [FromBody] PutMapComponentRequest request,
        CancellationToken cancellationToken)
    {
        if (id != request.Id)
        {
            return TypedResults.BadRequest("ID mismatch between route and request body.");
        }

        var result = await _mediator.Send(request, cancellationToken);
        return result.Match<Results<Ok<PutMapComponentResponse>, BadRequest<string>, NotFound>>(success => TypedResults.Ok(success),
            error => error switch
            {
                PutMapComponentError.MapComponentNotFound => TypedResults.NotFound(),
                PutMapComponentError.NameRequired => TypedResults.BadRequest("Name is required."),
                PutMapComponentError.ErrorUpdatingMapComponent => TypedResults.BadRequest(
                    "An error occurred while updating the map component."
                ),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }

    [HttpDelete("{id:guid}")]
    public async Task<Results<NoContent, BadRequest<string>, NotFound>> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var request = new DeleteMapComponentRequest
        {
            Id = id
        };

        var result = await _mediator.Send(request, cancellationToken);
        return result.Match<Results<NoContent, BadRequest<string>, NotFound>>(_ => TypedResults.NoContent(),
            error => error switch
            {
                DeleteMapComponentError.MapComponentNotFound => TypedResults.NotFound(),
                DeleteMapComponentError.ErrorDeletingMapComponent => TypedResults.BadRequest(
                    "An error occurred while deleting the map component."
                ),
                var _ => throw new ArgumentOutOfRangeException(nameof(error), error, null)
            }
        );
    }
}
