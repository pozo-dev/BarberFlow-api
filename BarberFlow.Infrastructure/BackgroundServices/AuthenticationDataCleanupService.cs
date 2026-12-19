using BarberFlow.Domain.Constants;
using BarberFlow.Domain.Interfaces.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BarberFlow.Infrastructure.BackgroundServices;

public sealed class AuthenticationDataCleanupService : BackgroundService
{
    private static readonly TimeSpan CleanupInterval = TimeSpan.FromHours(24);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AuthenticationDataCleanupService> _logger;

    public AuthenticationDataCleanupService(
        IServiceScopeFactory scopeFactory,
        ILogger<AuthenticationDataCleanupService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await RemoveExpiredCredentialsSafelyAsync(stoppingToken);

        using var timer = new PeriodicTimer(CleanupInterval);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await RemoveExpiredCredentialsSafelyAsync(stoppingToken);
        }
    }

    private async Task RemoveExpiredCredentialsSafelyAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var otpCodes = scope.ServiceProvider.GetRequiredService<IOtpCodeRepository>();
            var refreshTokens = scope.ServiceProvider.GetRequiredService<IRefreshTokenRepository>();
            var now = DateTimeOffset.UtcNow;

            var deletedOtpCodes = await otpCodes.DeleteExpiredBeforeAsync(
                now.AddHours(-AuthenticationSettings.OtpRetentionHours),
                cancellationToken);

            var deletedRefreshTokens = await refreshTokens.DeleteExpiredBeforeAsync(
                now.AddDays(-AuthenticationSettings.RefreshTokenRetentionDays),
                cancellationToken);

            if (deletedOtpCodes > 0 || deletedRefreshTokens > 0)
            {
                _logger.LogInformation(
                    "Authentication cleanup removed {OtpCodeCount} OTP codes and {RefreshTokenCount} refresh tokens.",
                    deletedOtpCodes,
                    deletedRefreshTokens);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Authentication credential cleanup failed.");
        }
    }
}
