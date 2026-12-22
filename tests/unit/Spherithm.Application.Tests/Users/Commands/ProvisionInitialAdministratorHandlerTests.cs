
using Spherithm.Application.Users.Abstractions;
using Spherithm.Application.Users.Commands;
using Spherithm.Domain.Entities;
using Spherithm.Domain.Enums;

namespace Spherithm.Application.Tests.Users.Commands;

public sealed class ProvisionInitialAdministratorHandlerTests
{
    [Fact]
    public async Task HandleAsync_ValidDetails_CreatesPlatformAdministrator()
    {
        var repository = new FakeUserRepository();
        var passwordService = new FakePasswordHashService();
        var handler = new ProvisionInitialAdministratorHandler(
            repository,
            passwordService);

        var result = await handler.HandleAsync(
            " ADMIN@example.com ",
            "Platform Admin",
            "secure-password-123");

        Assert.True(result);
        Assert.NotNull(repository.ProvisionedUser);
        Assert.Equal("admin@example.com", repository.ProvisionedUser.Email);
        Assert.Equal(UserRole.PlatformAdministrator, repository.ProvisionedUser.Role);
        Assert.Equal("hashed-password", repository.ProvisionedUser.PasswordHash);
        Assert.Equal("secure-password-123", passwordService.LastPassword);
    }

    [Fact]
    public async Task HandleAsync_ExistingAccount_ReturnsFalse()
    {
        var repository = new FakeUserRepository
        {
            ProvisionResult = false
        };

        var handler = new ProvisionInitialAdministratorHandler(
            repository,
            new FakePasswordHashService());

        var result = await handler.HandleAsync(
            "admin@example.com",
            "Platform Admin",
            "secure-password-123");

        Assert.False(result);
    }

    [Theory]
    [InlineData("", "Platform Admin", "secure-password-123")]
    [InlineData("admin@example.com", "", "secure-password-123")]
    [InlineData("admin@example.com", "Platform Admin", "")]
    public async Task HandleAsync_MissingRequiredDetails_ThrowsArgumentException(
        string email,
        string displayName,
        string password)
    {
        var handler = new ProvisionInitialAdministratorHandler(
            new FakeUserRepository(),
            new FakePasswordHashService());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            handler.HandleAsync(email, displayName, password));
    }

    [Fact]
    public async Task HandleAsync_ShortPassword_ThrowsArgumentException()
    {
        var handler = new ProvisionInitialAdministratorHandler(
            new FakeUserRepository(),
            new FakePasswordHashService());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            handler.HandleAsync(
                "admin@example.com",
                "Platform Admin",
                "short-pass"));
    }

    private sealed class FakeUserRepository : IUserRepository
    {
        public User? ProvisionedUser { get; private set; }

        public bool ProvisionResult { get; set; } = true;

        public Task<User?> FindByEmailAsync(
            string normalizedEmail,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<User?>(null);
        }

        public Task<bool> ProvisionInitialAdministratorAsync(
            User administrator,
            CancellationToken cancellationToken = default)
        {
            ProvisionedUser = administrator;
            return Task.FromResult(ProvisionResult);
        }
    }

    private sealed class FakePasswordHashService : IPasswordHashService
    {
        public string? LastPassword { get; private set; }

        public string HashPassword(string password)
        {
            LastPassword = password;
            return "hashed-password";
        }

        public bool VerifyPassword(
            string passwordHash,
            string providedPassword)
        {
            return false;
        }
    }
}
