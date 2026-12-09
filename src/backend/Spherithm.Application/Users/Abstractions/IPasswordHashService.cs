namespace Spherithm.Application.Users.Abstractions;

public interface IPasswordHashService
{
    string HashPassword(string password);

    bool VerifyPassword(string passwordHash, string providedPassword);
}
