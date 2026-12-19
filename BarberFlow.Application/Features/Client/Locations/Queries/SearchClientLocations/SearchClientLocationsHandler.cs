using BarberFlow.Domain.Interfaces.Repositories;
using MediatR;
using System.Globalization;
using System.Text;

namespace BarberFlow.Application.Features.Client.Locations.Queries.SearchClientLocations;

public sealed class SearchClientLocationsHandler
    : IRequestHandler<SearchClientLocationsQuery, IReadOnlyList<ClientLocationOptionDto>>
{
    private const int MaximumResults = 20;
    private readonly ILocationSearchRepository _locationSearchRepository;

    public SearchClientLocationsHandler(ILocationSearchRepository locationSearchRepository)
    {
        _locationSearchRepository = locationSearchRepository;
    }

    public async Task<IReadOnlyList<ClientLocationOptionDto>> Handle(
        SearchClientLocationsQuery request,
        CancellationToken cancellationToken)
    {
        var search = Normalize(request.Search);
        if (search.Length < 3)
        {
            return Array.Empty<ClientLocationOptionDto>();
        }

        var locations = await _locationSearchRepository.SearchAsync(
            search,
            MaximumResults,
            cancellationToken);

        return locations
            .Select(location => new ClientLocationOptionDto(
                location.Id,
                location.DisplayName,
                location.AdministrativeArea.AdministrativeAreaType.Name))
            .ToList();
    }

    private static string Normalize(string value) => new string(
        value.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD)
            .Where(character =>
                CharUnicodeInfo.GetUnicodeCategory(character) !=
                UnicodeCategory.NonSpacingMark)
            .ToArray());
}
