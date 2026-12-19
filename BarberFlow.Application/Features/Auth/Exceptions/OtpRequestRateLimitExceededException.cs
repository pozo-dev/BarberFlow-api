namespace BarberFlow.Application.Features.Auth.Exceptions;

public sealed class OtpRequestRateLimitExceededException : Exception
{
    public OtpRequestRateLimitExceededException()
        : base("Has solicitado demasiados códigos. Intenta nuevamente en unos minutos.")
    {
    }
}
