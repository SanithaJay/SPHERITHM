using Spherithm.Application.Users.Abstractions;
using Spherithm.Domain.Entities;
using Spherithm.Domain.Enums;

namespace Spherithm.Application.Users.Commands;

public sealed class ProvisionInitialAdministratorHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHashService _passwordHashService;

    public ProvisionInitialAdministratorHandler(
        IUserRepository userRepository,
        IPasswordHashService passwordHashService)
    {
        _userRepository = userRepository;
        _passwordHashService = passwordHashService;
    }

    public async Task<bool> HandleAsync(
        string email,
        string displayName,
        string password,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(displayName) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException(
                "Email, display name and password are required.");
        }

        if (password.Length < 12)
        {
            throw new ArgumentException(
                "Administrator password must contain at least 12 characters.");
        }

        var normalizedEmail = email.Trim().ToLowerInvariant();

        var passwordHash =
            _passwordHashService.HashPassword(password);

        var administrator = new User(
            normalizedEmail,
            displayName,
            passwordHash,
            UserRole.PlatformAdministrator);

        return await _userRepository.ProvisionInitialAdministratorAsync(
            administrator,
            cancellationToken);
    }
}
