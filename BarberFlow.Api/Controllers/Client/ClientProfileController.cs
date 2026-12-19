using BarberFlow.Application.Features.Client.Profile;
using BarberFlow.Application.Features.Client.Profile.Commands.UpdateMyClientHomeLocation;
using BarberFlow.Application.Features.Client.Profile.Queries.GetMyClientProfile;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarberFlow.Api.Controllers.Client;

[ApiController]
[Authorize]
[Route("api/client/profile")]
public sealed class ClientProfileController : ControllerBase
{
    private readonly IMediator _mediator;

    public ClientProfileController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<ClientProfileDto>> Get(CancellationToken cancellationToken) =>
        Ok(await _mediator.Send(new GetMyClientProfileQuery(), cancellationToken));

    [HttpPut("location")]
    public async Task<ActionResult<ClientProfileDto>> UpdateLocation(
        UpdateMyClientHomeLocationCommand command,
        CancellationToken cancellationToken) =>
        Ok(await _mediator.Send(command, cancellationToken));
}
