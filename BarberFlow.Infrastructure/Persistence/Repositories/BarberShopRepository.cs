using BarberFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BarberFlow.Infrastructure.Persistence.Repositories;
public class BarberShopRepository : IBarberShopRepository
{
    private readonly BarberFlowDbContext _context;
    private readonly Dictionary<int, IReadOnlyCollection<int>> _locationScopeCache = [];

    public BarberShopRepository(BarberFlowDbContext context)
    {
        _context = context;
    }

    public Task<BarberShop?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return _context.BarberShops
            .AsNoTracking()
            .FirstOrDefaultAsync(
                b => b.Id == id,
                cancellationToken);
    }

    public async Task<BarberShop?> GetByOwnerUserIdAsync(
        Guid ownerUserId,
        CancellationToken cancellationToken)
    {
        return await _context.BarberShops
            .Include(x => x.Branches)
                .ThenInclude(x => x.LocationSearch)
            .Include(x => x.Branches)
                .ThenInclude(x => x.Schedules)
            .FirstOrDefaultAsync(
                x => x.OwnerUserId == ownerUserId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<BarberShop>> SearchActiveAsync(
        string? search,
        int? locationSearchId,
        int skip,
        int take,
        CancellationToken cancellationToken)
    {
        var locationIds = locationSearchId is > 0
            ? await GetLocationScopeIdsAsync(locationSearchId.Value, cancellationToken)
            : null;

        return await (await BuildActiveSearchQuery(search, locationSearchId, cancellationToken))
            .Include(shop => shop.Branches.Where(branch =>
                branch.IsActive &&
                branch.Schedules.Any(schedule => !schedule.IsClosed) &&
                _context.Collaborators.Any(collaborator =>
                    collaborator.BranchId == branch.Id && collaborator.IsActive) &&
                (locationIds == null || locationIds.Contains(branch.LocationSearchId))))
                .ThenInclude(branch => branch.LocationSearch)
            .OrderBy(shop => shop.Name)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountActiveAsync(
        string? search,
        int? locationSearchId,
        CancellationToken cancellationToken) =>
        CountActiveAsyncCore(search, locationSearchId, cancellationToken);

    private async Task<int> CountActiveAsyncCore(
        string? search,
        int? locationSearchId,
        CancellationToken cancellationToken)
    {
        return await (await BuildActiveSearchQuery(search, locationSearchId, cancellationToken))
            .CountAsync(cancellationToken);
    }

    private async Task<IQueryable<BarberShop>> BuildActiveSearchQuery(
        string? search,
        int? locationSearchId,
        CancellationToken cancellationToken)
    {
        var query = _context.BarberShops
            .AsNoTracking()
            .Where(shop =>
                shop.IsActive &&
                shop.Services.Any(service => service.IsActive) &&
                shop.Branches.Any(branch =>
                    branch.IsActive &&
                    branch.Schedules.Any(schedule => !schedule.IsClosed) &&
                    _context.Collaborators.Any(collaborator =>
                        collaborator.BranchId == branch.Id && collaborator.IsActive)));

        if (!string.IsNullOrWhiteSpace(search))
        {
            var value = search.Trim();
            query = query.Where(shop =>
                shop.Name.Contains(value) ||
                shop.Description.Contains(value) ||
                shop.Branches.Any(branch => branch.LocationSearch.DisplayName.Contains(value)));
        }

        if (locationSearchId is > 0)
        {
            var locationIds = await GetLocationScopeIdsAsync(
                locationSearchId.Value,
                cancellationToken);
            query = query.Where(shop =>
                shop.Branches.Any(branch =>
                    branch.IsActive && locationIds.Contains(branch.LocationSearchId)));
        }

        return query;
    }

    private async Task<IReadOnlyCollection<int>> GetLocationScopeIdsAsync(
        int locationSearchId,
        CancellationToken cancellationToken)
    {
        if (_locationScopeCache.TryGetValue(locationSearchId, out var cachedLocationIds))
        {
            return cachedLocationIds;
        }

        var rootAreaId = await _context.LocationSearches
            .AsNoTracking()
            .Where(location => location.Id == locationSearchId)
            .Select(location => (int?)location.AdministrativeAreaId)
            .SingleOrDefaultAsync(cancellationToken);

        if (rootAreaId is null)
        {
            return _locationScopeCache[locationSearchId] = Array.Empty<int>();
        }

        var areaIds = new HashSet<int> { rootAreaId.Value };
        var frontier = areaIds.ToArray();

        while (frontier.Length > 0)
        {
            var children = await _context.AdministrativeAreas
                .AsNoTracking()
                .Where(area => area.ParentId.HasValue && frontier.Contains(area.ParentId.Value))
                .Select(area => area.Id)
                .ToListAsync(cancellationToken);

            frontier = children.Where(areaIds.Add).ToArray();
        }

        var locationIds = await _context.LocationSearches
            .AsNoTracking()
            .Where(location => areaIds.Contains(location.AdministrativeAreaId))
            .Select(location => location.Id)
            .ToListAsync(cancellationToken);
        return _locationScopeCache[locationSearchId] = locationIds;
    }

    public Task<BarberShop?> GetActiveWithDetailsAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return _context.BarberShops
            .AsNoTracking()
            .Where(shop =>
                shop.Id == id &&
                shop.IsActive &&
                shop.Services.Any(service => service.IsActive) &&
                shop.Branches.Any(branch =>
                    branch.IsActive &&
                    _context.Collaborators.Any(collaborator =>
                        collaborator.BranchId == branch.Id && collaborator.IsActive)))
            .Include(shop => shop.Branches.Where(branch =>
                branch.IsActive &&
                branch.Schedules.Any(schedule => !schedule.IsClosed) &&
                _context.Collaborators.Any(collaborator =>
                    collaborator.BranchId == branch.Id && collaborator.IsActive)))
                .ThenInclude(branch => branch.Schedules)
            .Include(shop => shop.Branches.Where(branch =>
                branch.IsActive &&
                branch.Schedules.Any(schedule => !schedule.IsClosed) &&
                _context.Collaborators.Any(collaborator =>
                    collaborator.BranchId == branch.Id && collaborator.IsActive)))
                .ThenInclude(branch => branch.LocationSearch)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public void Add(
        BarberShop barberShop)
    {
        _context.BarberShops.Add(barberShop);
    }

    public void Update(
        BarberShop barberShop)
    {
        _context.BarberShops.Update(barberShop);
    }
}
