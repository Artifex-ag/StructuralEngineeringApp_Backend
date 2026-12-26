using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataContext.EFCore.Migrations.HeatCalc;

/// <inheritdoc />
public partial class _20261125151107_ChangeLocationOfTablesToOtherSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "heat_calc");

        migrationBuilder.RenameTable(
            name: "WeatherConditions",
            newName: "WeatherConditions",
            newSchema: "heat_calc");

        migrationBuilder.RenameTable(
            name: "Structures",
            newName: "Structures",
            newSchema: "heat_calc");

        migrationBuilder.RenameTable(
            name: "Regions",
            newName: "Regions",
            newSchema: "heat_calc");

        migrationBuilder.RenameTable(
            name: "MaterialSubClasses",
            newName: "MaterialSubClasses",
            newSchema: "heat_calc");

        migrationBuilder.RenameTable(
            name: "Materials",
            newName: "Materials",
            newSchema: "heat_calc");

        migrationBuilder.RenameTable(
            name: "MaterialClasses",
            newName: "MaterialClasses",
            newSchema: "heat_calc");

        migrationBuilder.RenameTable(
            name: "MaterialCategories",
            newName: "MaterialCategories",
            newSchema: "heat_calc");

        migrationBuilder.RenameTable(
            name: "Layers",
            newName: "Layers",
            newSchema: "heat_calc");

        migrationBuilder.RenameTable(
            name: "DewPointTemperatures",
            newName: "DewPointTemperatures",
            newSchema: "heat_calc");

        migrationBuilder.RenameTable(
            name: "DesignTemperatureDifferences",
            newName: "DesignTemperatureDifferences",
            newSchema: "heat_calc");

        migrationBuilder.RenameTable(
            name: "CoeffNs",
            newName: "CoeffNs",
            newSchema: "heat_calc");

        migrationBuilder.RenameTable(
            name: "CoeffAlphaNs",
            newName: "CoeffAlphaNs",
            newSchema: "heat_calc");

        migrationBuilder.RenameTable(
            name: "CoeffAlphaBs",
            newName: "CoeffAlphaBs",
            newSchema: "heat_calc");

        migrationBuilder.RenameTable(
            name: "CityWeatherData",
            newName: "CityWeatherData",
            newSchema: "heat_calc");

        migrationBuilder.RenameTable(
            name: "Cities",
            newName: "Cities",
            newSchema: "heat_calc");

        migrationBuilder.RenameTable(
            name: "BuildingTypes",
            newName: "BuildingTypes",
            newSchema: "heat_calc");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameTable(
            name: "WeatherConditions",
            schema: "heat_calc",
            newName: "WeatherConditions");

        migrationBuilder.RenameTable(
            name: "Structures",
            schema: "heat_calc",
            newName: "Structures");

        migrationBuilder.RenameTable(
            name: "Regions",
            schema: "heat_calc",
            newName: "Regions");

        migrationBuilder.RenameTable(
            name: "MaterialSubClasses",
            schema: "heat_calc",
            newName: "MaterialSubClasses");

        migrationBuilder.RenameTable(
            name: "Materials",
            schema: "heat_calc",
            newName: "Materials");

        migrationBuilder.RenameTable(
            name: "MaterialClasses",
            schema: "heat_calc",
            newName: "MaterialClasses");

        migrationBuilder.RenameTable(
            name: "MaterialCategories",
            schema: "heat_calc",
            newName: "MaterialCategories");

        migrationBuilder.RenameTable(
            name: "Layers",
            schema: "heat_calc",
            newName: "Layers");

        migrationBuilder.RenameTable(
            name: "DewPointTemperatures",
            schema: "heat_calc",
            newName: "DewPointTemperatures");

        migrationBuilder.RenameTable(
            name: "DesignTemperatureDifferences",
            schema: "heat_calc",
            newName: "DesignTemperatureDifferences");

        migrationBuilder.RenameTable(
            name: "CoeffNs",
            schema: "heat_calc",
            newName: "CoeffNs");

        migrationBuilder.RenameTable(
            name: "CoeffAlphaNs",
            schema: "heat_calc",
            newName: "CoeffAlphaNs");

        migrationBuilder.RenameTable(
            name: "CoeffAlphaBs",
            schema: "heat_calc",
            newName: "CoeffAlphaBs");

        migrationBuilder.RenameTable(
            name: "CityWeatherData",
            schema: "heat_calc",
            newName: "CityWeatherData");

        migrationBuilder.RenameTable(
            name: "Cities",
            schema: "heat_calc",
            newName: "Cities");

        migrationBuilder.RenameTable(
            name: "BuildingTypes",
            schema: "heat_calc",
            newName: "BuildingTypes");
    }
}
