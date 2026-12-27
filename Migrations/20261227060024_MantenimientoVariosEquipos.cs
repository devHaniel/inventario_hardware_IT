using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace monitor_equipos.Migrations
{
    /// <inheritdoc />
    public partial class MantenimientoVariosEquipos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MantenimientoEquipos",
                columns: table => new
                {
                    MantenimientoId = table.Column<int>(type: "integer", nullable: false),
                    EquipoId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MantenimientoEquipos", x => new { x.MantenimientoId, x.EquipoId });
                    table.ForeignKey(
                        name: "FK_MantenimientoEquipos_Equipos_EquipoId",
                        column: x => x.EquipoId,
                        principalTable: "Equipos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MantenimientoEquipos_Mantenimientos_MantenimientoId",
                        column: x => x.MantenimientoId,
                        principalTable: "Mantenimientos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MantenimientoEquipos_EquipoId",
                table: "MantenimientoEquipos",
                column: "EquipoId");

            migrationBuilder.Sql(
                """
                INSERT INTO "MantenimientoEquipos" ("MantenimientoId", "EquipoId")
                SELECT "Id", "EquipoId"
                FROM "Mantenimientos";
                """);

            migrationBuilder.DropForeignKey(
                name: "FK_Mantenimientos_Equipos_EquipoId",
                table: "Mantenimientos");

            migrationBuilder.DropIndex(
                name: "IX_Mantenimientos_EquipoId",
                table: "Mantenimientos");

            migrationBuilder.DropColumn(
                name: "EquipoId",
                table: "Mantenimientos");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EquipoId",
                table: "Mantenimientos",
                type: "integer",
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE "Mantenimientos" AS mantenimiento
                SET "EquipoId" = asociacion."EquipoId"
                FROM (
                    SELECT DISTINCT ON ("MantenimientoId")
                        "MantenimientoId",
                        "EquipoId"
                    FROM "MantenimientoEquipos"
                    ORDER BY "MantenimientoId", "EquipoId"
                ) AS asociacion
                WHERE mantenimiento."Id" = asociacion."MantenimientoId";

                INSERT INTO "Mantenimientos" (
                    "Descripcion",
                    "FechaProgramada",
                    "FechaInicio",
                    "FechaFin",
                    "Estado",
                    "Prioridad",
                    "Costo",
                    "Observaciones",
                    "Tipo",
                    "EquipoId"
                )
                SELECT
                    mantenimiento."Descripcion",
                    mantenimiento."FechaProgramada",
                    mantenimiento."FechaInicio",
                    mantenimiento."FechaFin",
                    mantenimiento."Estado",
                    mantenimiento."Prioridad",
                    mantenimiento."Costo",
                    mantenimiento."Observaciones",
                    mantenimiento."Tipo",
                    asociacion."EquipoId"
                FROM "Mantenimientos" AS mantenimiento
                JOIN "MantenimientoEquipos" AS asociacion
                    ON asociacion."MantenimientoId" = mantenimiento."Id"
                WHERE asociacion."EquipoId" <> (
                    SELECT MIN(primera."EquipoId")
                    FROM "MantenimientoEquipos" AS primera
                    WHERE primera."MantenimientoId" = mantenimiento."Id"
                );
                """);

            migrationBuilder.AlterColumn<int>(
                name: "EquipoId",
                table: "Mantenimientos",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.DropTable(
                name: "MantenimientoEquipos");

            migrationBuilder.CreateIndex(
                name: "IX_Mantenimientos_EquipoId",
                table: "Mantenimientos",
                column: "EquipoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Mantenimientos_Equipos_EquipoId",
                table: "Mantenimientos",
                column: "EquipoId",
                principalTable: "Equipos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
