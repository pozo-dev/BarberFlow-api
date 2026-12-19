using BarberFlow.Application.Features.Client.Locations.Queries.SearchClientLocations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberFlow.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/client/locations")]
public sealed class ClientLocationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ClientLocationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ClientLocationOptionDto>>> Search(
        [FromQuery] string search,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new SearchClientLocationsQuery(search ?? string.Empty),
            cancellationToken);
        return Ok(result);
    }
}
