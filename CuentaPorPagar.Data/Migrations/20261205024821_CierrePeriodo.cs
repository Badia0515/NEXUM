using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CuentaPorPagar.Data.Migrations;

/// <inheritdoc />
public partial class _20261205024821_CierrePeriodo : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "CierresPeriodo",
            columns: table => new
            {
                CierrePeriodoId = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                NumeroCierre = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Periodo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                FechaCierre = table.Column<DateOnly>(type: "date", nullable: false),
                UsuarioId = table.Column<int>(type: "int", nullable: false),
                CantidadFacturasProcesadas = table.Column<int>(type: "int", nullable: false),
                Estado = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Observaciones = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CierresPeriodo", x => x.CierrePeriodoId);
                table.ForeignKey(
                    name: "FK_CierresPeriodo_Usuario_UsuarioId",
                    column: x => x.UsuarioId,
                    principalTable: "Usuario",
                    principalColumn: "UsuarioId");
            });

        migrationBuilder.CreateIndex(
            name: "IX_CierresPeriodo_UsuarioId",
            table: "CierresPeriodo",
            column: "UsuarioId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CierresPeriodo");
    }
}
