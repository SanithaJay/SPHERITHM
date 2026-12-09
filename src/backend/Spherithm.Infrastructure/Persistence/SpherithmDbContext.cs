using Microsoft.EntityFrameworkCore;
using Spherithm.Domain.Entities;
using Spherithm.Domain.Enums;

namespace Spherithm.Infrastructure.Persistence;

public sealed class SpherithmDbContext : DbContext
{
    public SpherithmDbContext(
        DbContextOptions<SpherithmDbContext> options)
        : base(options)
    {
    }

    public DbSet<Dataset> Datasets => Set<Dataset>();

    public DbSet<User> Users => Set<User>();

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

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");

            entity.HasKey(user => user.Id);

            entity.Property(user => user.Id)
                .HasColumnName("id")
                .HasColumnType("char(36)")
                .ValueGeneratedNever();

            entity.Property(user => user.Email)
                .HasColumnName("email")
                .HasMaxLength(254)
                .IsRequired();

            entity.Property(user => user.DisplayName)
                .HasColumnName("display_name")
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(user => user.PasswordHash)
                .HasColumnName("password_hash")
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(user => user.Role)
                .HasColumnName("role")
                .HasConversion<string>()
                .HasMaxLength(40)
                .IsRequired();

            entity.Property(user => user.IsActive)
                .HasColumnName("is_active")
                .IsRequired();

            entity.Property(user => user.CreatedAtUtc)
                .HasColumnName("created_at_utc")
                .HasColumnType("datetime(6)")
                .IsRequired();

            entity.HasIndex(user => user.Email)
                .IsUnique()
                .HasDatabaseName("ux_users_email");
        });
    }
}
