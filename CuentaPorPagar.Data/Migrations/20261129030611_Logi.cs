using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CuentaPorPagar.Data.Migrations;

/// <inheritdoc />
public partial class _20261129030611_Logi : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Aprovaciones_Usuarios_UsuarioId",
            table: "Aprovaciones");

        migrationBuilder.DropForeignKey(
            name: "FK_transacciones_Usuarios_UsuarioId",
            table: "transacciones");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Usuarios",
            table: "Usuarios");

        migrationBuilder.RenameTable(
            name: "Usuarios",
            newName: "Usuario");

        migrationBuilder.AddColumn<string>(
            name: "Apellido",
            table: "Usuario",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Usuario",
            table: "Usuario",
            column: "UsuarioId");

        migrationBuilder.AddForeignKey(
            name: "FK_Aprovaciones_Usuario_UsuarioId",
            table: "Aprovaciones",
            column: "UsuarioId",
            principalTable: "Usuario",
            principalColumn: "UsuarioId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_transacciones_Usuario_UsuarioId",
            table: "transacciones",
            column: "UsuarioId",
            principalTable: "Usuario",
            principalColumn: "UsuarioId",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Aprovaciones_Usuario_UsuarioId",
            table: "Aprovaciones");

        migrationBuilder.DropForeignKey(
            name: "FK_transacciones_Usuario_UsuarioId",
            table: "transacciones");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Usuario",
            table: "Usuario");

        migrationBuilder.DropColumn(
            name: "Apellido",
            table: "Usuario");

        migrationBuilder.RenameTable(
            name: "Usuario",
            newName: "Usuarios");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Usuarios",
            table: "Usuarios",
            column: "UsuarioId");

        migrationBuilder.AddForeignKey(
            name: "FK_Aprovaciones_Usuarios_UsuarioId",
            table: "Aprovaciones",
            column: "UsuarioId",
            principalTable: "Usuarios",
            principalColumn: "UsuarioId",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_transacciones_Usuarios_UsuarioId",
            table: "transacciones",
            column: "UsuarioId",
            principalTable: "Usuarios",
            principalColumn: "UsuarioId",
            onDelete: ReferentialAction.Cascade);
    }
}
