using Spherithm.Application.Datasets.Abstractions;
using Spherithm.Domain.Entities;

namespace Spherithm.Application.Datasets.Commands;

public sealed class RegisterDatasetHandler
{
    private readonly IDatasetRepository _repository;

    public RegisterDatasetHandler(IDatasetRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> HandleAsync(
        RegisterDatasetCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var dataset = new Dataset(
            command.Name,
            command.Description,
            command.OwnerId);

        await _repository.AddAsync(dataset, cancellationToken);

        return dataset.Id;
    }
}