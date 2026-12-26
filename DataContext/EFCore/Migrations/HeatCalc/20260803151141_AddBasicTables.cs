using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DataContext.EFCore.Migrations.HeatCalc
{
    /// <inheritdoc />
    public partial class AddBasicTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BuildingTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Temperature = table.Column<int>(type: "integer", nullable: false),
                    Humidity = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BuildingTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CoeffAlphaBs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoeffAlphaBs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CoeffAlphaNs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoeffAlphaNs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CoeffNs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoeffNs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DesignTemperatureDifference",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: false),
                    HasFormula = table.Column<bool>(type: "boolean", nullable: false),
                    WallValue = table.Column<int>(type: "integer", nullable: true),
                    RoofValue = table.Column<int>(type: "integer", nullable: true),
                    SlabValue = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DesignTemperatureDifference", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MaterialClasses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialClasses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Regions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Regions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MaterialSubClasses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: false),
                    MaterialClassId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialSubClasses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaterialSubClasses_MaterialClasses_MaterialClassId",
                        column: x => x.MaterialClassId,
                        principalTable: "MaterialClasses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    AirTempColdDay_098 = table.Column<int>(type: "integer", nullable: false),
                    AirTempColdDay_092 = table.Column<int>(type: "integer", nullable: false),
                    AirTempColdFiveDay_098 = table.Column<int>(type: "integer", nullable: false),
                    AirTempColdFiveDay_092 = table.Column<int>(type: "integer", nullable: false),
                    RegionId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cities_Regions_RegionId",
                        column: x => x.RegionId,
                        principalTable: "Regions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Materials",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IsStandardMaterial = table.Column<bool>(type: "boolean", nullable: false),
                    MaterialDescription = table.Column<string>(type: "text", nullable: false),
                    Density = table.Column<int>(type: "integer", nullable: false),
                    ThermalConductivity_A = table.Column<double>(type: "double precision", nullable: false),
                    ThermalConductivity_B = table.Column<double>(type: "double precision", nullable: false),
                    HeatAbsorption_A = table.Column<double>(type: "double precision", nullable: false),
                    HeatAbsorption_B = table.Column<double>(type: "double precision", nullable: false),
                    WaterVaporPermeability = table.Column<double>(type: "double precision", nullable: false),
                    MaterialSubClassId = table.Column<int>(type: "integer", nullable: true),
                    MaterialClassId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Materials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Materials_MaterialClasses_MaterialClassId",
                        column: x => x.MaterialClassId,
                        principalTable: "MaterialClasses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Materials_MaterialSubClasses_MaterialSubClassId",
                        column: x => x.MaterialSubClassId,
                        principalTable: "MaterialSubClasses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Structures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ProjectName = table.Column<string>(type: "text", nullable: false),
                    StructureName = table.Column<string>(type: "text", nullable: false),
                    StructureType = table.Column<int>(type: "integer", nullable: false),
                    RegionId = table.Column<int>(type: "integer", nullable: true),
                    CityId = table.Column<int>(type: "integer", nullable: true),
                    BuildingTypeId = table.Column<int>(type: "integer", nullable: true),
                    CoeffAlphaBId = table.Column<int>(type: "integer", nullable: true),
                    CoeffAlphaNId = table.Column<int>(type: "integer", nullable: true),
                    CoeffNId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Structures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Structures_BuildingTypes_BuildingTypeId",
                        column: x => x.BuildingTypeId,
                        principalTable: "BuildingTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Structures_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Structures_CoeffAlphaBs_CoeffAlphaBId",
                        column: x => x.CoeffAlphaBId,
                        principalTable: "CoeffAlphaBs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Structures_CoeffAlphaNs_CoeffAlphaNId",
                        column: x => x.CoeffAlphaNId,
                        principalTable: "CoeffAlphaNs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Structures_CoeffNs_CoeffNId",
                        column: x => x.CoeffNId,
                        principalTable: "CoeffNs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Structures_Regions_RegionId",
                        column: x => x.RegionId,
                        principalTable: "Regions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Layers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MaterialId = table.Column<int>(type: "integer", nullable: false),
                    StructureId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Layers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Layers_Materials_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Layers_Structures_StructureId",
                        column: x => x.StructureId,
                        principalTable: "Structures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cities_RegionId",
                table: "Cities",
                column: "RegionId");

            migrationBuilder.CreateIndex(
                name: "IX_Layers_MaterialId",
                table: "Layers",
                column: "MaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_Layers_StructureId",
                table: "Layers",
                column: "StructureId");

            migrationBuilder.CreateIndex(
                name: "IX_Materials_MaterialClassId",
                table: "Materials",
                column: "MaterialClassId");

            migrationBuilder.CreateIndex(
                name: "IX_Materials_MaterialSubClassId",
                table: "Materials",
                column: "MaterialSubClassId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialSubClasses_MaterialClassId",
                table: "MaterialSubClasses",
                column: "MaterialClassId");

            migrationBuilder.CreateIndex(
                name: "IX_Structures_BuildingTypeId",
                table: "Structures",
                column: "BuildingTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Structures_CityId",
                table: "Structures",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_Structures_CoeffAlphaBId",
                table: "Structures",
                column: "CoeffAlphaBId");

            migrationBuilder.CreateIndex(
                name: "IX_Structures_CoeffAlphaNId",
                table: "Structures",
                column: "CoeffAlphaNId");

            migrationBuilder.CreateIndex(
                name: "IX_Structures_CoeffNId",
                table: "Structures",
                column: "CoeffNId");

            migrationBuilder.CreateIndex(
                name: "IX_Structures_RegionId",
                table: "Structures",
                column: "RegionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DesignTemperatureDifference");

            migrationBuilder.DropTable(
                name: "Layers");

            migrationBuilder.DropTable(
                name: "Materials");

            migrationBuilder.DropTable(
                name: "Structures");

            migrationBuilder.DropTable(
                name: "MaterialSubClasses");

            migrationBuilder.DropTable(
                name: "BuildingTypes");

            migrationBuilder.DropTable(
                name: "Cities");

            migrationBuilder.DropTable(
                name: "CoeffAlphaBs");

            migrationBuilder.DropTable(
                name: "CoeffAlphaNs");

            migrationBuilder.DropTable(
                name: "CoeffNs");

            migrationBuilder.DropTable(
                name: "MaterialClasses");

            migrationBuilder.DropTable(
                name: "Regions");
        }
    }
}
