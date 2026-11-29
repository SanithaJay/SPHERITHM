using Spherithm.Application.Datasets.Abstractions;
using Spherithm.Application.Datasets.Commands;
using Spherithm.Domain.Entities;

namespace Spherithm.Application.Tests;

public class RegisterDatasetHandlerTests
{
    private static readonly Guid ValidOwnerId =
        Guid.Parse("11111111-1111-1111-1111-111111111111");

    [Fact]
    public async Task HandleAsync_WithValidCommand_CreatesAndSavesDataset()
    {
        var repository = new FakeDatasetRepository();
        var handler = new RegisterDatasetHandler(repository);

        var command = new RegisterDatasetCommand(
            "Barnard's Star observations",
            "SPHEREx observation dataset",
            ValidOwnerId);

        var datasetId = await handler.HandleAsync(command);

        Assert.NotEqual(Guid.Empty, datasetId);
        Assert.NotNull(repository.SavedDataset);
        Assert.Equal(datasetId, repository.SavedDataset.Id);
        Assert.Equal(
            "Barnard's Star observations",
            repository.SavedDataset.Name);
        Assert.Equal(
            "SPHEREx observation dataset",
            repository.SavedDataset.Description);
        Assert.Equal(ValidOwnerId, repository.SavedDataset.OwnerId);
    }

    [Fact]
    public async Task HandleAsync_WithInvalidDatasetName_ThrowsException()
    {
        var repository = new FakeDatasetRepository();
        var handler = new RegisterDatasetHandler(repository);

        var command = new RegisterDatasetCommand(
            "",
            null,
            ValidOwnerId);

        await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(command));

        Assert.Null(repository.SavedDataset);
    }

    [Fact]
    public async Task HandleAsync_WithEmptyOwnerId_ThrowsException()
    {
        var repository = new FakeDatasetRepository();
        var handler = new RegisterDatasetHandler(repository);

        var command = new RegisterDatasetCommand(
            "Test dataset",
            null,
            Guid.Empty);

        await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(command));

        Assert.Null(repository.SavedDataset);
    }

    [Fact]
    public async Task HandleAsync_PassesCancellationTokenToRepository()
    {
        var repository = new FakeDatasetRepository();
        var handler = new RegisterDatasetHandler(repository);

        using var cancellationSource = new CancellationTokenSource();

        var command = new RegisterDatasetCommand(
            "Test dataset",
            null,
            ValidOwnerId);

        await handler.HandleAsync(
            command,
            cancellationSource.Token);

        Assert.Equal(
            cancellationSource.Token,
            repository.ReceivedCancellationToken);
    }

    private sealed class FakeDatasetRepository : IDatasetRepository
    {
        public Dataset? SavedDataset { get; private set; }

        public CancellationToken ReceivedCancellationToken { get; private set; }

        public Task AddAsync(
            Dataset dataset,
            CancellationToken cancellationToken = default)
        {
            SavedDataset = dataset;
            ReceivedCancellationToken = cancellationToken;

            return Task.CompletedTask;
        }
    }
}
