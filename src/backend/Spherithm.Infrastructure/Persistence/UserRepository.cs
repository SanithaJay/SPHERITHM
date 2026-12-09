using Microsoft.EntityFrameworkCore;
using Spherithm.Application.Users.Abstractions;
using Spherithm.Domain.Entities;

namespace Spherithm.Infrastructure.Persistence;

public sealed class UserRepository : IUserRepository
{
    private readonly SpherithmDbContext _dbContext;

    public UserRepository(SpherithmDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<User?> FindByEmailAsync(
        string normalizedEmail,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(
                user => user.Email == normalizedEmail,
                cancellationToken);
    }
}
