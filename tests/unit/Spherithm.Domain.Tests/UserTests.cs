using Spherithm.Domain.Entities;
using Spherithm.Domain.Enums;

namespace Spherithm.Domain.Tests;

public sealed class UserTests
{
    [Fact]
    public void Constructor_CreatesActiveUserWithNormalizedEmail()
    {
        var user = new User(
            "  TEST@EXAMPLE.COM ",
            " Test User ",
            "encoded-password-hash",
            UserRole.ResearchAnalyst);

        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal("test@example.com", user.Email);
        Assert.Equal("Test User", user.DisplayName);
        Assert.Equal("encoded-password-hash", user.PasswordHash);
        Assert.Equal(UserRole.ResearchAnalyst, user.Role);
        Assert.True(user.IsActive);
        Assert.True(user.CreatedAtUtc <= DateTime.UtcNow);
    }

    [Fact]
    public void Constructor_RejectsEmptyEmail()
    {
        Assert.Throws<ArgumentException>(() =>
            new User(
                " ",
                "Test User",
                "hash",
                UserRole.Auditor));
    }

    [Fact]
    public void Constructor_RejectsInvalidEmail()
    {
        Assert.Throws<ArgumentException>(() =>
            new User(
                "invalid-email",
                "Test User",
                "hash",
                UserRole.Auditor));
    }

    [Fact]
    public void Constructor_RejectsEmptyDisplayName()
    {
        Assert.Throws<ArgumentException>(() =>
            new User(
                "test@example.com",
                " ",
                "hash",
                UserRole.Auditor));
    }

    [Fact]
    public void Constructor_RejectsEmptyPasswordHash()
    {
        Assert.Throws<ArgumentException>(() =>
            new User(
                "test@example.com",
                "Test User",
                " ",
                UserRole.Auditor));
    }

    [Fact]
    public void Deactivate_MakesUserInactive()
    {
        var user = new User(
            "test@example.com",
            "Test User",
            "hash",
            UserRole.Auditor);

        user.Deactivate();

        Assert.False(user.IsActive);
    }
}
