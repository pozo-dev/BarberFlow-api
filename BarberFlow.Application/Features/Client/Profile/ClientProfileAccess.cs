using BarberFlow.Application.Common.Exceptions;
using BarberFlow.Application.Common.Interfaces;
using BarberFlow.Domain.Constants;
using BarberFlow.Domain.Interfaces.Repositories;

namespace BarberFlow.Application.Features.Client.Profile;

public sealed class ClientProfileAccess
{
    private readonly ICurrentUserService _currentUser;
    private readonly IUserProfileRepository _userProfiles;
    private readonly IUserRepository _users;

    public ClientProfileAccess(
        ICurrentUserService currentUser,
        IUserProfileRepository userProfiles,
        IUserRepository users) =>
        (_currentUser, _userProfiles, _users) =
        (currentUser, userProfiles, users);

    public async Task<BarberFlow.Domain.Entities.User> GetCurrentAsync(
        CancellationToken cancellationToken,
        bool forUpdate = false)
    {
        if (_currentUser.ProfileId == Guid.Empty)
            throw new CurrentProfileUnavailableException();

        var userProfile = await _userProfiles.GetByIdAsync(
            _currentUser.ProfileId,
            cancellationToken);
        if (userProfile?.RoleId != RoleIds.Client || !userProfile.IsActive)
            throw new ForbiddenAccessException();

        var user = forUpdate
            ? await _users.GetByIdForUpdateAsync(userProfile.UserId, cancellationToken)
            : await _users.GetByIdWithHomeLocationAsync(userProfile.UserId, cancellationToken);
        if (user is null)
            throw new CurrentProfileUnavailableException();

        return user;
    }
}
