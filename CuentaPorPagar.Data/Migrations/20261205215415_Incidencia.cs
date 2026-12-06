using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CuentaPorPagar.Data.Migrations;

/// <inheritdoc />
public partial class _20261205215415_Incidencia : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Incidencias",
            columns: table => new
            {
                IncidenciaId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UsuarioId = table.Column<int>(type: "int", nullable: false),
                TipoIncidencia = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                FechaRegistro = table.Column<DateOnly>(type: "date", nullable: false),
                Observaciones = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Incidencias", x => x.IncidenciaId);
                table.ForeignKey(
                    name: "FK_Incidencias_Usuario_UsuarioId",
                    column: x => x.UsuarioId,
                    principalTable: "Usuario",
                    principalColumn: "UsuarioId");
            });

        migrationBuilder.CreateIndex(
            name: "IX_Incidencias_UsuarioId",
            table: "Incidencias",
            column: "UsuarioId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Incidencias");
    }
}
