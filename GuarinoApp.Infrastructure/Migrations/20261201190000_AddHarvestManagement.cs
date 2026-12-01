using GuarinoApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GuarinoApp.Infrastructure.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261201190000_AddHarvestManagement")]
public partial class AddHarvestManagement : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "PlanificacionesCosecha",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                LoteId = table.Column<int>(type: "int", nullable: false),
                Campania = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                FechaInicioEstimada = table.Column<DateTime>(type: "datetime2", nullable: false),
                FechaFinEstimada = table.Column<DateTime>(type: "datetime2", nullable: false),
                KilosEstimados = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                Estado = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Prioridad = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                RecomendacionAgronomica = table.Column<string>(type: "nvarchar(max)", nullable: true),
                FuenteEstimacion = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                ConfianzaEstimacion = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PlanificacionesCosecha", x => x.Id);
                table.ForeignKey("FK_PlanificacionesCosecha_Lotes_LoteId", x => x.LoteId, "Lotes", "Id", onDelete: ReferentialAction.Restrict);
            });
        migrationBuilder.CreateIndex("IX_PlanificacionesCosecha_LoteId_Campania", "PlanificacionesCosecha", new[] { "LoteId", "Campania" }, unique: true);

        migrationBuilder.CreateTable(
            name: "ObservacionesTeledeteccion",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                LoteId = table.Column<int>(type: "int", nullable: false),
                CapturadaEnUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                Fuente = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                Indice = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                ValorIndice = table.Column<decimal>(type: "decimal(10,5)", precision: 10, scale: 5, nullable: false),
                CoberturaNubesPorcentaje = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                ResolucionMetros = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: true),
                Confianza = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: true),
                RecursoUri = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                Diagnostico = table.Column<string>(type: "nvarchar(max)", nullable: true),
                EstadoValidacion = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ObservacionesTeledeteccion", x => x.Id);
                table.ForeignKey("FK_ObservacionesTeledeteccion_Lotes_LoteId", x => x.LoteId, "Lotes", "Id", onDelete: ReferentialAction.Restrict);
            });
        migrationBuilder.CreateIndex("IX_ObservacionesTeledeteccion_LoteId_CapturadaEnUtc", "ObservacionesTeledeteccion", new[] { "LoteId", "CapturadaEnUtc" });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("ObservacionesTeledeteccion");
        migrationBuilder.DropTable("PlanificacionesCosecha");
    }
}
