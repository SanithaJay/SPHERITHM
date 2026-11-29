using Spherithm.Domain.Entities;

namespace Spherithm.Domain.Tests;

public class DatasetTests
{
    private static readonly Guid ValidOwnerId =
        Guid.Parse("11111111-1111-1111-1111-111111111111");

    [Fact]
    public void Constructor_WithValidData_CreatesDataset()
    {
        var beforeCreation = DateTime.UtcNow;

        var dataset = new Dataset(
            "Barnard's Star observations",
            "SPHEREx observation dataset",
            ValidOwnerId);

        var afterCreation = DateTime.UtcNow;

        Assert.NotEqual(Guid.Empty, dataset.Id);
        Assert.Equal("Barnard's Star observations", dataset.Name);
        Assert.Equal("SPHEREx observation dataset", dataset.Description);
        Assert.Equal(ValidOwnerId, dataset.OwnerId);
        Assert.InRange(
            dataset.CreatedAtUtc,
            beforeCreation,
            afterCreation);
    }

    [Fact]
    public void Constructor_WithEmptyName_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Dataset("", "Description", ValidOwnerId));
    }

    [Fact]
    public void Constructor_WithWhitespaceName_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Dataset("   ", "Description", ValidOwnerId));
    }

    [Fact]
    public void Constructor_WithEmptyOwnerId_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Dataset("Test dataset", null, Guid.Empty));
    }

    [Fact]
    public void Constructor_WithNameExceeding200Characters_ThrowsArgumentException()
    {
        var name = new string('A', 201);

        Assert.Throws<ArgumentException>(() =>
            new Dataset(name, null, ValidOwnerId));
    }

    [Fact]
    public void Constructor_WithDescriptionExceeding2000Characters_ThrowsArgumentException()
    {
        var description = new string('A', 2001);

        Assert.Throws<ArgumentException>(() =>
            new Dataset("Test dataset", description, ValidOwnerId));
    }

    [Fact]
    public void Constructor_TrimsNameAndDescription()
    {
        var dataset = new Dataset(
            "  Test dataset  ",
            "  Test description  ",
            ValidOwnerId);

        Assert.Equal("Test dataset", dataset.Name);
        Assert.Equal("Test description", dataset.Description);
    }

    [Fact]
    public void Constructor_WithNullDescription_CreatesDataset()
    {
        var dataset = new Dataset(
            "Test dataset",
            null,
            ValidOwnerId);

        Assert.Null(dataset.Description);
    }

    [Fact]
    public void Constructor_WithWhitespaceDescription_NormalizesToNull()
    {
        var dataset = new Dataset(
            "Test dataset",
            "   ",
            ValidOwnerId);

        Assert.Null(dataset.Description);
    }
}
