using Microsoft.EntityFrameworkCore;
using Spherithm.Domain.Entities;

namespace Spherithm.Infrastructure.Persistence;

public sealed class SpherithmDbContext : DbContext
{
    public SpherithmDbContext(
        DbContextOptions<SpherithmDbContext> options)
        : base(options)
    {
    }

    public DbSet<Dataset> Datasets => Set<Dataset>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Dataset>(entity =>
        {
            entity.ToTable("datasets");

            entity.HasKey(dataset => dataset.Id);

            entity.Property(dataset => dataset.Id)
                .HasColumnName("id")
                .HasColumnType("char(36)")
                .ValueGeneratedNever();

            entity.Property(dataset => dataset.Name)
                .HasColumnName("name")
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(dataset => dataset.Description)
                .HasColumnName("description")
                .HasMaxLength(2000)
                .IsRequired(false);

            entity.Property(dataset => dataset.OwnerId)
                .HasColumnName("owner_id")
                .HasColumnType("char(36)")
                .IsRequired();

            entity.Property(dataset => dataset.CreatedAtUtc)
                .HasColumnName("created_at_utc")
                .HasColumnType("datetime(6)")
                .IsRequired();

            entity.HasIndex(dataset => dataset.OwnerId)
                .HasDatabaseName("ix_datasets_owner_id");
        });
    }
}
