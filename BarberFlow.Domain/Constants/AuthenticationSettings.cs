namespace BarberFlow.Domain.Constants;
public class AuthenticationSettings
{
    public const int OtpExpirationMinutes = 3;

    public const int OtpMaxAttempts = 5;

    public const int OtpRequestWindowMinutes = 10;

    public const int OtpMaxRequestsPerWindow = 3;

    public const int RefreshTokenExpirationDays = 7;

    public const int OtpRetentionHours = 24;

    public const int RefreshTokenRetentionDays = 7;
}
