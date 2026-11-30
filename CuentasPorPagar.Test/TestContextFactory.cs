using CuentasPorPagar.Data;
using CuentasPorPagar.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CuentasPorPagar.Test;

/// <summary>
/// Fábrica de contextos en memoria reutilizable para todos los tests.
/// Cada instancia usa su propio nombre de base de datos para garantizar aislamiento.
/// </summary>
public class TestContextFactory : IDbContextFactory<ContextBD>
{
    private readonly DbContextOptions<ContextBD> _options;

    public TestContextFactory(string dbName)
    {
        _options = new DbContextOptionsBuilder<ContextBD>()
            .UseInMemoryDatabase(dbName)
            .Options;
    }

    public ContextBD CreateDbContext() => new(_options);

    public Task<ContextBD> CreateDbContextAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(CreateDbContext());

    /// Siembra datos base comunes (proveedor, factura, usuario).
    public async Task SeedBaseAsync()
    {
        await using var contexto = CreateDbContext();

        if (!contexto.Proveedores.Any())
        {
            contexto.Proveedores.Add(new Proveedores
            {
                ProveedorId = 1,
                Nombre = "Proveedor Test",
                Rnc = "101-00001-1",
                Telefono = "809-000-0001",
                Direccion = "Calle Test #1",
                Balance = 0,
                Estado = true
            });
        }

        if (!contexto.Facturas.Any())
        {
            contexto.Facturas.Add(new Facturas
            {
                FacturasId = 1,
                NumFactura = 1001,
                ProveedorId = 1,
                Fecha = DateOnly.FromDateTime(DateTime.Today),
                FechaVencimiento = DateOnly.FromDateTime(DateTime.Today.AddDays(30)),
                Estado = "Pendiente"
            });
        }

        if (!contexto.Usuario.Any())
        {
            contexto.Usuario.Add(new Usuarios
            {
                UsuarioId = 1,
                Nombre = "Admin",
                Apellido = "Test",
                Email = "admin@test.com",
                Password = "hashed",
                Rol = "Empleado"
            });
        }

        await contexto.SaveChangesAsync();
    }
}
