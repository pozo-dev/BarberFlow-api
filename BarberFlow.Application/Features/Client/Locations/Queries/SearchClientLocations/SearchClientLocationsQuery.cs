using MediatR;

namespace BarberFlow.Application.Features.Client.Locations.Queries.SearchClientLocations;

public sealed record SearchClientLocationsQuery(string Search)
    : IRequest<IReadOnlyList<ClientLocationOptionDto>>;

public sealed record ClientLocationOptionDto(
    int LocationSearchId,
    string DisplayName,
    string Type);
