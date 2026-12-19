using MediatR;

namespace BarberFlow.Application.Features.Client.Profile.Queries.GetMyClientProfile;

public sealed record GetMyClientProfileQuery : IRequest<ClientProfileDto>;

public sealed class GetMyClientProfileHandler
    : IRequestHandler<GetMyClientProfileQuery, ClientProfileDto>
{
    private readonly ClientProfileAccess _access;

    public GetMyClientProfileHandler(ClientProfileAccess access) => _access = access;

    public async Task<ClientProfileDto> Handle(
        GetMyClientProfileQuery request,
        CancellationToken cancellationToken)
    {
        var user = await _access.GetCurrentAsync(cancellationToken);
        return new ClientProfileDto
        {
            HomeLocationSearchId = user.HomeLocationSearchId,
            HomeLocationDisplayName = user.HomeLocation?.DisplayName,
            HomeLocationType = user.HomeLocation?.AdministrativeArea
                .AdministrativeAreaType.Name,
        };
    }
}
