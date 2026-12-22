using Spherithm.Application.Users.Abstractions;
using Spherithm.Application.Users.Commands;
using Spherithm.Domain.Entities;
using Spherithm.Domain.Enums;

namespace Spherithm.Application.Tests.Users.Commands;

public sealed class AuthenticateUserHandlerTests
{
    [Fact]
    public async Task HandleAsync_ValidCredentials_ReturnsUser()
    {
        var user = CreateUser();
        var repository = new FakeUserRepository(user);
        var passwordService = new FakePasswordHashService();
        var handler = new AuthenticateUserHandler(repository, passwordService);

        var result = await handler.HandleAsync(
            "  ANALYST@example.com  ",
            "correct-password");

        Assert.Same(user, result);
        Assert.Equal("analyst@example.com", repository.LastRequestedEmail);
    }

    [Fact]
    public async Task HandleAsync_InvalidPassword_ReturnsNull()
    {
        var repository = new FakeUserRepository(CreateUser());
        var handler = new AuthenticateUserHandler(
            repository,
            new FakePasswordHashService());

        var result = await handler.HandleAsync(
            "analyst@example.com",
            "wrong-password");

        Assert.Null(result);
    }

    [Fact]
    public async Task HandleAsync_UnknownEmail_ReturnsNull()
    {
        var repository = new FakeUserRepository(null);
        var handler = new AuthenticateUserHandler(
            repository,
            new FakePasswordHashService());

        var result = await handler.HandleAsync(
            "unknown@example.com",
            "correct-password");

        Assert.Null(result);
    }

    [Fact]
    public async Task HandleAsync_InactiveUser_ReturnsNull()
    {
        var user = CreateUser();
        user.Deactivate();

        var handler = new AuthenticateUserHandler(
            new FakeUserRepository(user),
            new FakePasswordHashService());

        var result = await handler.HandleAsync(
            "analyst@example.com",
            "correct-password");

        Assert.Null(result);
    }

    [Theory]
    [InlineData("", "correct-password")]
    [InlineData("analyst@example.com", "")]
    [InlineData(" ", "correct-password")]
    [InlineData("analyst@example.com", " ")]
    public async Task HandleAsync_BlankCredentials_ReturnsNull(
        string email,
        string password)
    {
        var repository = new FakeUserRepository(CreateUser());
        var handler = new AuthenticateUserHandler(
            repository,
            new FakePasswordHashService());

        var result = await handler.HandleAsync(email, password);

        Assert.Null(result);
        Assert.Null(repository.LastRequestedEmail);
    }

    private static User CreateUser()
    {
        return new User(
            "analyst@example.com",
            "Test Analyst",
            "valid-hash",
            UserRole.ResearchAnalyst);
    }

    private sealed class FakeUserRepository : IUserRepository
    {
        private readonly User? _user;

        public string? LastRequestedEmail { get; private set; }

        public FakeUserRepository(User? user)
        {
            _user = user;
        }

        public Task<User?> FindByEmailAsync(
            string normalizedEmail,
            CancellationToken cancellationToken = default)
        {
            LastRequestedEmail = normalizedEmail;
            return Task.FromResult(_user);
        }
public Task<bool> ProvisionInitialAdministratorAsync(
    User administrator,
    CancellationToken cancellationToken = default)
{
    return Task.FromResult(false);
}
    }

    private sealed class FakePasswordHashService : IPasswordHashService
    {
        public string HashPassword(string password) => "valid-hash";

        public bool VerifyPassword(
            string passwordHash,
            string providedPassword)
        {
            return passwordHash == "valid-hash"
                && providedPassword == "correct-password";
        }
    }
}
