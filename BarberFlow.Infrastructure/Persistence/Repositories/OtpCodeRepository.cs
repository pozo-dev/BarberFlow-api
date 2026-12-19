using BarberFlow.Domain.Entities;
using BarberFlow.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BarberFlow.Infrastructure.Persistence.Repositories;
public class OtpCodeRepository : IOtpCodeRepository
{
    private readonly BarberFlowDbContext _context;

    public OtpCodeRepository(BarberFlowDbContext context)
    {
        _context = context;
    }

    public void Add(OtpCode otp)
    {
        _context.OtpCodes.Add(otp);
    }

    public async Task<OtpCode?> GetByIdAsync(Guid otpId, CancellationToken cancellationToken)
    {
        return await _context.OtpCodes
                        .FirstOrDefaultAsync(
                            x => x.Id == otpId,
                            cancellationToken);
    }

    public async Task<OtpCode?> GetLastValidOtpAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _context.OtpCodes
                        .Where(x => x.UserId == userId && !x.IsUsed && x.ExpiresAt > DateTimeOffset.UtcNow)
                        .OrderByDescending(x => x.CreatedAt)
                        .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task InvalidateAllAsync(Guid userId, CancellationToken cancellationToken)
    {
        var otpCodes = await _context.OtpCodes
                              .Where(x => x.UserId == userId && !x.IsUsed)
                              .ToListAsync(cancellationToken);

        foreach (var optCode in otpCodes)
        {
            optCode.MarkAsUsed();
        }
    }

    public Task<int> CountIssuedSinceAsync(
        Guid userId,
        DateTimeOffset since,
        CancellationToken cancellationToken)
    {
        return _context.OtpCodes
            .CountAsync(x => x.UserId == userId && x.CreatedAt >= since, cancellationToken);
    }

    public Task<int> DeleteExpiredBeforeAsync(
        DateTimeOffset threshold,
        CancellationToken cancellationToken)
    {
        return _context.OtpCodes
            .Where(x => x.ExpiresAt <= threshold)
            .ExecuteDeleteAsync(cancellationToken);
    }
}
