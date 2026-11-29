namespace Spherithm.Application.Datasets.Commands;

public sealed record RegisterDatasetCommand(
    string Name,
    string? Description,
    Guid OwnerId
);