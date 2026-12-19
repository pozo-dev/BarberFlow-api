using BarberFlow.Domain.Entities;
using BarberFlow.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BarberFlow.Infrastructure.Persistence.Repositories;
public class UserRepository : IUserRepository
{
    private readonly BarberFlowDbContext _context;

    public UserRepository(BarberFlowDbContext context)
    {
        _context = context;
    }

    public void Add(User user)
    {
        _context.Users.Add(user);
    }

    public Task<User?> GetByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken)
    {
        return _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber, cancellationToken);
    }

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public Task<User?> GetByIdWithHomeLocationAsync(
        Guid id,
        CancellationToken cancellationToken) =>
        _context.Users
            .AsNoTracking()
            .Include(user => user.HomeLocation)
                .ThenInclude(location => location!.AdministrativeArea)
                    .ThenInclude(area => area.AdministrativeAreaType)
            .SingleOrDefaultAsync(user => user.Id == id, cancellationToken);

    public Task<User?> GetByIdForUpdateAsync(
        Guid id,
        CancellationToken cancellationToken) =>
        _context.Users
            .Include(user => user.HomeLocation)
                .ThenInclude(location => location!.AdministrativeArea)
                    .ThenInclude(area => area.AdministrativeAreaType)
            .SingleOrDefaultAsync(user => user.Id == id, cancellationToken);
}
