using BarberFlow.Domain.Interfaces;
using BarberFlow.Domain.Interfaces.Repositories;
using BarberFlow.Application.Features.Client.Appointments;
using BarberFlow.Infrastructure.Persistence.Repositories.Client;
using BarberFlow.Application.Features.Owner.Appointments;
using BarberFlow.Application.Features.Barber.Appointments;
using BarberFlow.Infrastructure.Persistence.Repositories.Owner;
using BarberFlow.Infrastructure.Persistence.Repositories.Barber;
using BarberFlow.Infrastructure.Persistence;
using BarberFlow.Infrastructure.Persistence.Repositories;
using BarberFlow.Infrastructure.BackgroundServices;
using Microsoft.Extensions.DependencyInjection;

namespace BarberFlow.Infrastructure.Extensions;
public static class RepositoryExtensions
{
    public static IServiceCollection AddRepositories(
        this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserProfileRepository, UserProfileRepository>();
        services.AddScoped<IOtpCodeRepository, OtpCodeRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddHostedService<AuthenticationDataCleanupService>();
        services.AddScoped<IBarberShopRepository, BarberShopRepository>();
        services.AddScoped<IServiceRepository, ServiceRepository>();
        services.AddScoped<IServicePriceRepository, ServicePriceRepository>();
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddScoped<IAppointmentActivityRepository, AppointmentActivityRepository>();
        services.AddScoped<IClientAppointmentRepository, ClientAppointmentRepository>();
        services.AddScoped<IOwnerAppointmentRepository, OwnerAppointmentRepository>();
        services.AddScoped<IBarberAppointmentRepository, BarberAppointmentRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IBranchRepository, BranchRepository>();
        services.AddScoped<IBarberAssignmentRepository, BarberAssignmentRepository>();
        services.AddScoped<ICollaboratorRepository, CollaboratorRepository>();
        services.AddScoped<ICollaboratorAvailabilityRepository, CollaboratorAvailabilityRepository>();
        services.AddScoped<IAvailabilityRequestRepository, AvailabilityRequestRepository>();
        services.AddScoped<BarberFlow.Application.Features.Barber.Availability.BarberAvailabilityAccess>();
        services.AddScoped<BarberFlow.Application.Features.Owner.Availability.OwnerAvailabilityAccess>();
        services.AddScoped<ILocationSearchRepository, LocationSearchRepository>();
        services.AddScoped<BarberFlow.Application.Features.Client.Profile.ClientProfileAccess>();

        return services;
    }
}
