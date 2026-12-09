using Spherithm.Domain.Enums;

namespace Spherithm.Domain.Entities;

public sealed class User
{
    public Guid Id { get; private set; }

    public string Email { get; private set; } = string.Empty;

    public string DisplayName { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public UserRole Role { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private User()
    {
    }

    public User(
        string email,
        string displayName,
        string passwordHash,
        UserRole role)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException(
                "Email is required.", nameof(email));

        var normalizedEmail = email.Trim().ToLowerInvariant();

        if (normalizedEmail.Length > 254 ||
            !normalizedEmail.Contains('@') ||
            normalizedEmail.StartsWith('@') ||
            normalizedEmail.EndsWith('@'))
            throw new ArgumentException(
                "A valid email address is required.", nameof(email));

        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException(
                "Display name is required.", nameof(displayName));

        if (displayName.Trim().Length > 150)
            throw new ArgumentException(
                "Display name cannot exceed 150 characters.",
                nameof(displayName));

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException(
                "Password hash is required.", nameof(passwordHash));

        if (passwordHash.Length > 500)
            throw new ArgumentException(
                "Password hash cannot exceed 500 characters.",
                nameof(passwordHash));

        if (!Enum.IsDefined(role))
            throw new ArgumentOutOfRangeException(
                nameof(role), "User role is invalid.");

        Id = Guid.NewGuid();
        Email = normalizedEmail;
        DisplayName = displayName.Trim();
        PasswordHash = passwordHash;
        Role = role;
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
