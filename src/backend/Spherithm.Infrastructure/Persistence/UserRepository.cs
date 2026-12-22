using System.Data;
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

    public async Task<bool> ProvisionInitialAdministratorAsync(
        User administrator,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        var existingUsers = await _dbContext.Users
            .AnyAsync(cancellationToken);

        if (existingUsers)
        {
            await transaction.RollbackAsync(cancellationToken);
            return false;
        }

        await _dbContext.Users.AddAsync(
            administrator,
            cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return true;
    }
}
