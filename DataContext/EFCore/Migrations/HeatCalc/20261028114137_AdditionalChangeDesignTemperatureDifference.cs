using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataContext.EFCore.Migrations.HeatCalc
{
    /// <inheritdoc />
    public partial class AdditionalChangeDesignTemperatureDifference : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "WallValue",
                table: "DesignTemperatureDifferences",
                type: "varchar(30)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(13)");

            migrationBuilder.AlterColumn<string>(
                name: "RoofValue",
                table: "DesignTemperatureDifferences",
                type: "varchar(30)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(13)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "WallValue",
                table: "DesignTemperatureDifferences",
                type: "varchar(13)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(30)");

            migrationBuilder.AlterColumn<string>(
                name: "RoofValue",
                table: "DesignTemperatureDifferences",
                type: "varchar(13)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(30)");
        }
    }
}
