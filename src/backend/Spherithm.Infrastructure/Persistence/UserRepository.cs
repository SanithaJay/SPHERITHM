using System.Data;
using Microsoft.EntityFrameworkCore;
using Spherithm.Application.Users.Abstractions;
using Spherithm.Domain.Entities;

namespace Spherithm.Infrastructure.Persistence;

public sealed class UserRepository : IUserRepository
{
    private const string InitialAdministratorLock =
        "spherithm_initial_admin_provisioning";

    private const int LockTimeoutSeconds = 15;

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
        var connection = _dbContext.Database.GetDbConnection();
        var openedHere = connection.State != ConnectionState.Open;
        var lockAcquired = false;

        try
        {
            if (openedHere)
            {
                await connection.OpenAsync(cancellationToken);
            }

            await using (var lockCommand = connection.CreateCommand())
            {
                lockCommand.CommandText =
                    $"SELECT GET_LOCK('{InitialAdministratorLock}', {LockTimeoutSeconds})";

                var result = await lockCommand.ExecuteScalarAsync(
                    cancellationToken);

                lockAcquired = result is not null &&
                    Convert.ToInt32(result) == 1;
            }

            if (!lockAcquired)
            {
                throw new InvalidOperationException(
                    "Could not acquire the initial administrator provisioning lock.");
            }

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
        finally
        {
            try
            {
                if (lockAcquired &&
                    connection.State == ConnectionState.Open)
                {
                    await using var releaseCommand =
                        connection.CreateCommand();

                    releaseCommand.CommandText =
                        $"SELECT RELEASE_LOCK('{InitialAdministratorLock}')";

                    await releaseCommand.ExecuteScalarAsync(
                        CancellationToken.None);
                }
            }
            finally
            {
                if (openedHere &&
                    connection.State != ConnectionState.Closed)
                {
                    await connection.CloseAsync();
                }
            }
        }
    }
}
