using BarberFlow.Domain.Interfaces;
using BarberFlow.Domain.Interfaces.Repositories;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace BarberFlow.Application.Features.Client.Profile.Commands.UpdateMyClientHomeLocation;

public sealed class UpdateMyClientHomeLocationCommand : IRequest<ClientProfileDto>
{
    public int LocationSearchId { get; set; }
}

public sealed class UpdateMyClientHomeLocationHandler
    : IRequestHandler<UpdateMyClientHomeLocationCommand, ClientProfileDto>
{
    private readonly ClientProfileAccess _access;
    private readonly ILocationSearchRepository _locations;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateMyClientHomeLocationHandler(
        ClientProfileAccess access,
        ILocationSearchRepository locations,
        IUnitOfWork unitOfWork) =>
        (_access, _locations, _unitOfWork) = (access, locations, unitOfWork);

    public async Task<ClientProfileDto> Handle(
        UpdateMyClientHomeLocationCommand request,
        CancellationToken cancellationToken)
    {
        if (request.LocationSearchId <= 0)
        {
            throw new ValidationException("A valid home location is required.");
        }

        var location = await _locations.GetByIdAsync(
            request.LocationSearchId,
            cancellationToken);
        if (location is null)
            throw new ValidationException("A valid home location is required.");

        var user = await _access.GetCurrentAsync(cancellationToken, forUpdate: true);
        user.SetHomeLocation(request.LocationSearchId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ClientProfileDto
        {
            HomeLocationSearchId = location.Id,
            HomeLocationDisplayName = location.DisplayName,
            HomeLocationType = location.AdministrativeArea.AdministrativeAreaType.Name,
        };
    }
}
