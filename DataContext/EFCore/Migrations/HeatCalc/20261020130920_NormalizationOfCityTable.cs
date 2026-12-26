using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DataContext.EFCore.Migrations.HeatCalc
{
    /// <inheritdoc />
    public partial class NormalizationOfCityTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AirTempColdDay_092",
                table: "Cities");

            migrationBuilder.DropColumn(
                name: "AirTempColdDay_098",
                table: "Cities");

            migrationBuilder.DropColumn(
                name: "AirTempColdFiveDay_092",
                table: "Cities");

            migrationBuilder.DropColumn(
                name: "AirTempColdFiveDay_098",
                table: "Cities");

            migrationBuilder.CreateTable(
                name: "WeatherConditions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Duration = table.Column<int>(type: "integer", nullable: false),
                    Security = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WeatherConditions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CityWeatherData",
                columns: table => new
                {
                    CityId = table.Column<int>(type: "integer", nullable: false),
                    WeatherConditionId = table.Column<int>(type: "integer", nullable: false),
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Temperature = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CityWeatherData", x => new { x.CityId, x.WeatherConditionId });
                    table.ForeignKey(
                        name: "FK_CityWeatherData_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CityWeatherData_WeatherConditions_WeatherConditionId",
                        column: x => x.WeatherConditionId,
                        principalTable: "WeatherConditions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CityWeatherData_WeatherConditionId",
                table: "CityWeatherData",
                column: "WeatherConditionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CityWeatherData");

            migrationBuilder.DropTable(
                name: "WeatherConditions");

            migrationBuilder.AddColumn<int>(
                name: "AirTempColdDay_092",
                table: "Cities",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AirTempColdDay_098",
                table: "Cities",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AirTempColdFiveDay_092",
                table: "Cities",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AirTempColdFiveDay_098",
                table: "Cities",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
