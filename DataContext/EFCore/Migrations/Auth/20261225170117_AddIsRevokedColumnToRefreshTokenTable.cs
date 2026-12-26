using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataContext.EFCore.Migrations.Auth;

/// <inheritdoc />
public partial class _20261225170117_AddIsRevokedColumnToRefreshTokenTable : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "IsRevoked",
            schema: "auth",
            table: "RefreshTokens",
            type: "boolean",
            nullable: false,
            defaultValue: false);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "IsRevoked",
            schema: "auth",
            table: "RefreshTokens");
    }
}
