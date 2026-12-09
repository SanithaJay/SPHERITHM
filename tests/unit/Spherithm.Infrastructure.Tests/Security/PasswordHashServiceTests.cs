using Spherithm.Infrastructure.Security;

namespace Spherithm.Infrastructure.Tests.Security;

public sealed class PasswordHashServiceTests
{
    private readonly PasswordHashService _service = new();

    [Fact]
    public void HashPassword_ValidPassword_CreatesVerifiableHash()
    {
        const string password = "Strong-test-password-2026";

        var hash = _service.HashPassword(password);

        Assert.False(string.IsNullOrWhiteSpace(hash));
        Assert.NotEqual(password, hash);
        Assert.True(_service.VerifyPassword(hash, password));
    }

    [Fact]
    public void VerifyPassword_WrongPassword_ReturnsFalse()
    {
        var hash = _service.HashPassword("Correct-password-2026");

        Assert.False(_service.VerifyPassword(
            hash, "Incorrect-password-2026"));
    }

    [Fact]
    public void HashPassword_SamePassword_GeneratesDifferentHashes()
    {
        const string password = "Strong-test-password-2026";

        var firstHash = _service.HashPassword(password);
        var secondHash = _service.HashPassword(password);

        Assert.NotEqual(firstHash, secondHash);
        Assert.True(_service.VerifyPassword(firstHash, password));
        Assert.True(_service.VerifyPassword(secondHash, password));
    }

    [Fact]
    public void HashPassword_EmptyPassword_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => _service.HashPassword(string.Empty));
    }

    [Fact]
    public void VerifyPassword_EmptyHash_ReturnsFalse()
    {
        Assert.False(_service.VerifyPassword(
            string.Empty, "Some-password-2026"));
    }

    [Fact]
    public void VerifyPassword_EmptyProvidedPassword_ReturnsFalse()
    {
        var hash = _service.HashPassword("Strong-test-password-2026");

        Assert.False(_service.VerifyPassword(hash, string.Empty));
    }
}
