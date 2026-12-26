using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataContext.EFCore.Migrations.HeatCalc
{
    /// <inheritdoc />
    public partial class ChangeDesignTemperatureDifference : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HasFormula",
                table: "DesignTemperatureDifferences");

            migrationBuilder.AlterColumn<string>(
                name: "WallValue",
                table: "DesignTemperatureDifferences",
                type: "varchar(13)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(double),
                oldType: "double precision",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SlabValue",
                table: "DesignTemperatureDifferences",
                type: "text",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "double precision");

            migrationBuilder.AlterColumn<string>(
                name: "RoofValue",
                table: "DesignTemperatureDifferences",
                type: "varchar(13)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(double),
                oldType: "double precision",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<double>(
                name: "WallValue",
                table: "DesignTemperatureDifferences",
                type: "double precision",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(13)");

            migrationBuilder.AlterColumn<double>(
                name: "SlabValue",
                table: "DesignTemperatureDifferences",
                type: "double precision",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<double>(
                name: "RoofValue",
                table: "DesignTemperatureDifferences",
                type: "double precision",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(13)");

            migrationBuilder.AddColumn<bool>(
                name: "HasFormula",
                table: "DesignTemperatureDifferences",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
