using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataContext.EFCore.Migrations.HeatCalc
{
    /// <inheritdoc />
    public partial class AddChangesForCoeffPropertiesAndAddedDesignTempDiffTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_DesignTemperatureDifference",
                table: "DesignTemperatureDifference");

            migrationBuilder.RenameTable(
                name: "DesignTemperatureDifference",
                newName: "DesignTemperatureDifferences");

            migrationBuilder.AddColumn<int>(
                name: "DesignTemperatureDifferenceId",
                table: "Structures",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsRoof",
                table: "CoeffNs",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSlab",
                table: "CoeffNs",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsWall",
                table: "CoeffNs",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsRoof",
                table: "CoeffAlphaNs",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSlab",
                table: "CoeffAlphaNs",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsWall",
                table: "CoeffAlphaNs",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsRoof",
                table: "CoeffAlphaBs",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSlab",
                table: "CoeffAlphaBs",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsWall",
                table: "CoeffAlphaBs",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<double>(
                name: "WallValue",
                table: "DesignTemperatureDifferences",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<double>(
                name: "SlabValue",
                table: "DesignTemperatureDifferences",
                type: "double precision",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<double>(
                name: "RoofValue",
                table: "DesignTemperatureDifferences",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_DesignTemperatureDifferences",
                table: "DesignTemperatureDifferences",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Structures_DesignTemperatureDifferenceId",
                table: "Structures",
                column: "DesignTemperatureDifferenceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Structures_DesignTemperatureDifferences_DesignTemperatureDi~",
                table: "Structures",
                column: "DesignTemperatureDifferenceId",
                principalTable: "DesignTemperatureDifferences",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Structures_DesignTemperatureDifferences_DesignTemperatureDi~",
                table: "Structures");

            migrationBuilder.DropIndex(
                name: "IX_Structures_DesignTemperatureDifferenceId",
                table: "Structures");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DesignTemperatureDifferences",
                table: "DesignTemperatureDifferences");

            migrationBuilder.DropColumn(
                name: "DesignTemperatureDifferenceId",
                table: "Structures");

            migrationBuilder.DropColumn(
                name: "IsRoof",
                table: "CoeffNs");

            migrationBuilder.DropColumn(
                name: "IsSlab",
                table: "CoeffNs");

            migrationBuilder.DropColumn(
                name: "IsWall",
                table: "CoeffNs");

            migrationBuilder.DropColumn(
                name: "IsRoof",
                table: "CoeffAlphaNs");

            migrationBuilder.DropColumn(
                name: "IsSlab",
                table: "CoeffAlphaNs");

            migrationBuilder.DropColumn(
                name: "IsWall",
                table: "CoeffAlphaNs");

            migrationBuilder.DropColumn(
                name: "IsRoof",
                table: "CoeffAlphaBs");

            migrationBuilder.DropColumn(
                name: "IsSlab",
                table: "CoeffAlphaBs");

            migrationBuilder.DropColumn(
                name: "IsWall",
                table: "CoeffAlphaBs");

            migrationBuilder.RenameTable(
                name: "DesignTemperatureDifferences",
                newName: "DesignTemperatureDifference");

            migrationBuilder.AlterColumn<int>(
                name: "WallValue",
                table: "DesignTemperatureDifference",
                type: "integer",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "double precision");

            migrationBuilder.AlterColumn<int>(
                name: "SlabValue",
                table: "DesignTemperatureDifference",
                type: "integer",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "double precision");

            migrationBuilder.AlterColumn<int>(
                name: "RoofValue",
                table: "DesignTemperatureDifference",
                type: "integer",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "double precision");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DesignTemperatureDifference",
                table: "DesignTemperatureDifference",
                column: "Id");
        }
    }
}
