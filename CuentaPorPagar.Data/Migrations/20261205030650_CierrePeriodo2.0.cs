using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CuentaPorPagar.Data.Migrations;

/// <inheritdoc />
public partial class _20261205030650_CierrePeriodo20 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Estado",
            table: "CierresPeriodo");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Estado",
            table: "CierresPeriodo",
            type: "nvarchar(30)",
            maxLength: 30,
            nullable: false,
            defaultValue: "");
    }
}
