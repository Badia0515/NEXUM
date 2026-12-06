using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CuentaPorPagar.Data.Migrations;

/// <inheritdoc />
public partial class _20261205220248_Incidencia2 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "EmpleadoAsignadoId",
            table: "Incidencias",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<string>(
            name: "EstadoRevision",
            table: "Incidencias",
            type: "nvarchar(30)",
            maxLength: 30,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<int>(
            name: "FacturasId",
            table: "Incidencias",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<DateOnly>(
            name: "FechaRespuesta",
            table: "Incidencias",
            type: "date",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "RespuestaEmpleado",
            table: "Incidencias",
            type: "nvarchar(500)",
            maxLength: 500,
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Incidencias_EmpleadoAsignadoId",
            table: "Incidencias",
            column: "EmpleadoAsignadoId");

        migrationBuilder.CreateIndex(
            name: "IX_Incidencias_FacturasId",
            table: "Incidencias",
            column: "FacturasId");

        migrationBuilder.AddForeignKey(
            name: "FK_Incidencias_Facturas_FacturasId",
            table: "Incidencias",
            column: "FacturasId",
            principalTable: "Facturas",
            principalColumn: "FacturasId");

        migrationBuilder.AddForeignKey(
            name: "FK_Incidencias_Usuario_EmpleadoAsignadoId",
            table: "Incidencias",
            column: "EmpleadoAsignadoId",
            principalTable: "Usuario",
            principalColumn: "UsuarioId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Incidencias_Facturas_FacturasId",
            table: "Incidencias");

        migrationBuilder.DropForeignKey(
            name: "FK_Incidencias_Usuario_EmpleadoAsignadoId",
            table: "Incidencias");

        migrationBuilder.DropIndex(
            name: "IX_Incidencias_EmpleadoAsignadoId",
            table: "Incidencias");

        migrationBuilder.DropIndex(
            name: "IX_Incidencias_FacturasId",
            table: "Incidencias");

        migrationBuilder.DropColumn(
            name: "EmpleadoAsignadoId",
            table: "Incidencias");

        migrationBuilder.DropColumn(
            name: "EstadoRevision",
            table: "Incidencias");

        migrationBuilder.DropColumn(
            name: "FacturasId",
            table: "Incidencias");

        migrationBuilder.DropColumn(
            name: "FechaRespuesta",
            table: "Incidencias");

        migrationBuilder.DropColumn(
            name: "RespuestaEmpleado",
            table: "Incidencias");
    }
}
