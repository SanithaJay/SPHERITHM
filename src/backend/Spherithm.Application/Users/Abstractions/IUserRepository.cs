using Spherithm.Domain.Entities;

namespace Spherithm.Application.Users.Abstractions;

public interface IUserRepository
{
    Task<User?> FindByEmailAsync(
        string normalizedEmail,
        CancellationToken cancellationToken = default);

    Task<bool> ProvisionInitialAdministratorAsync(
        User administrator,
        CancellationToken cancellationToken = default);
}
