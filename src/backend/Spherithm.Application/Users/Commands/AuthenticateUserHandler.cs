using Spherithm.Application.Users.Abstractions;
using Spherithm.Domain.Entities;

namespace Spherithm.Application.Users.Commands;

public sealed class AuthenticateUserHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHashService _passwordHashService;

    public AuthenticateUserHandler(
        IUserRepository userRepository,
        IPasswordHashService passwordHashService)
    {
        _userRepository = userRepository;
        _passwordHashService = passwordHashService;
    }

    public async Task<User?> HandleAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            return null;
        }

        var normalizedEmail = email.Trim().ToLowerInvariant();

        var user = await _userRepository.FindByEmailAsync(
            normalizedEmail,
            cancellationToken);

        if (user is null || !user.IsActive)
        {
            return null;
        }

        var passwordValid = _passwordHashService.VerifyPassword(
            user.PasswordHash,
            password);

        return passwordValid ? user : null;
    }
}
