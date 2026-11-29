namespace Spherithm.Domain.Entities;

public sealed class Dataset
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public Guid OwnerId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private Dataset()
    {
    }

    public Dataset(
        string name,
        string? description,
        Guid ownerId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Dataset name is required.",
                nameof(name));

        if (ownerId == Guid.Empty)
            throw new ArgumentException(
                "Dataset owner is required.",
                nameof(ownerId));

        if (name.Trim().Length > 200)
            throw new ArgumentException(
                "Dataset name cannot exceed 200 characters.",
                nameof(name));

        if (description?.Length > 2000)
            throw new ArgumentException(
                "Dataset description cannot exceed 2000 characters.",
                nameof(description));

        Id = Guid.NewGuid();
        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();
        OwnerId = ownerId;
        CreatedAtUtc = DateTime.UtcNow;
    }
}