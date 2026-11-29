using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Spherithm.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RegisterDatasetMetadata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "checksum_sha256",
                table: "datasets");

            migrationBuilder.DropColumn(
                name: "file_name",
                table: "datasets");

            migrationBuilder.DropColumn(
                name: "format",
                table: "datasets");

            migrationBuilder.DropColumn(
                name: "size_in_bytes",
                table: "datasets");

            migrationBuilder.RenameColumn(
                name: "uploaded_at_utc",
                table: "datasets",
                newName: "created_at_utc");

            migrationBuilder.AddColumn<string>(
                name: "description",
                table: "datasets",
                type: "varchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "name",
                table: "datasets",
                type: "varchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "owner_id",
                table: "datasets",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "ix_datasets_owner_id",
                table: "datasets",
                column: "owner_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_datasets_owner_id",
                table: "datasets");

            migrationBuilder.DropColumn(
                name: "description",
                table: "datasets");

            migrationBuilder.DropColumn(
                name: "name",
                table: "datasets");

            migrationBuilder.DropColumn(
                name: "owner_id",
                table: "datasets");

            migrationBuilder.RenameColumn(
                name: "created_at_utc",
                table: "datasets",
                newName: "uploaded_at_utc");

            migrationBuilder.AddColumn<string>(
                name: "checksum_sha256",
                table: "datasets",
                type: "varchar(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "file_name",
                table: "datasets",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "format",
                table: "datasets",
                type: "varchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "size_in_bytes",
                table: "datasets",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }
    }
}
