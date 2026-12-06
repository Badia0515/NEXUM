using CuentasPorPagar.Data.Models;
using CuentasPorPagar.Services;

namespace CuentasPorPagar.Test;

public class DevolucionServiceTests
{
    private readonly TestContextFactory _factory;
    private readonly DevolucionesService _service;

    public DevolucionServiceTests()
    {
        _factory = new TestContextFactory($"DevolucionTests_{Guid.NewGuid()}");
        _service = new DevolucionesService(_factory);
    }

    [Fact]
    public async Task Insertar_FacturaValida_GuardaYActualizaEstadoYBalance()
    {
        await _factory.SeedBaseAsync();
        await using (var ctx = _factory.CreateDbContext())
        {
            var proveedor = await ctx.Proveedores.FindAsync(1);
            proveedor!.Balance = 10000;
            await ctx.SaveChangesAsync();
        }

        var devolucion = new Devoluciones
        {
            FacturasId = 1,
            Fecha = new DateOnly(2026, 12, 2),
            Monto = 2000,
            Motivo = "Mercancia dañada"
        };

        var resultado = await _service.Insertar(devolucion);

        Assert.True(resultado);
        await using var verificar = _factory.CreateDbContext();
        var factura = await verificar.Facturas.FindAsync(1);
        var prov = await verificar.Proveedores.FindAsync(1);
        Assert.Equal("Devuelto", factura!.Estado);
        Assert.Equal(8000, prov!.Balance);
    }

    [Fact]
    public async Task Insertar_FacturaInexistente_RetornaFalse()
    {
        var devolucion = new Devoluciones
        {
            FacturasId = 9999,
            Fecha = new DateOnly(2026, 12, 2),
            Monto = 500,
            Motivo = "No existe"
        };

        var resultado = await _service.Insertar(devolucion);

        Assert.False(resultado);
    }

    [Fact]
    public async Task Buscar_DevolucionExistente_RetornaConFacturaYProveedor()
    {
        await _factory.SeedBaseAsync();
        var devolucion = new Devoluciones
        {
            FacturasId = 1,
            Fecha = new DateOnly(2026, 12, 2),
            Monto = 1000,
            Motivo = "Error de precio"
        };
        await _service.Insertar(devolucion);

        var result = await _service.Buscar(devolucion.DevolucionId);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.NotNull(result.Value!.Factura);
        Assert.NotNull(result.Value!.Factura.Proveedor);
    }

    [Fact]
    public async Task Existe_DevolucionExistente_RetornaTrue()
    {
        await _factory.SeedBaseAsync();
        var devolucion = new Devoluciones
        {
            FacturasId = 1,
            Fecha = new DateOnly(2026, 12, 2),
            Monto = 1000,
            Motivo = "Producto defectuoso"
        };
        await _service.Insertar(devolucion);

        Assert.True(await _service.Existe(devolucion.DevolucionId));
        Assert.False(await _service.Existe(9999));
    }

    [Fact]
    public async Task GetList_ConCriterio_RetornaFiltradas()
    {
        await _factory.SeedBaseAsync();
        await _service.Insertar(new Devoluciones
        {
            FacturasId = 1,
            Fecha = new DateOnly(2026, 12, 2),
            Monto = 1500,
            Motivo = "Daño"
        });

        var result = await _service.GetList(d => d.Monto >= 1000);

        Assert.True(result.IsSuccess);
        Assert.Single(result.Value!);
    }

    [Fact]
    public async Task Eliminar_DevolucionExistente_NoAfectaFacturaNiProveedor()
    {
        await _factory.SeedBaseAsync();
        var devolucion = new Devoluciones
        {
            FacturasId = 1,
            Fecha = new DateOnly(2026, 12, 2),
            Monto = 1500,
            Motivo = "Prueba eliminacion"
        };
        await _service.Insertar(devolucion);

        var result = await _service.Eliminar(devolucion.DevolucionId);

        Assert.True(result.IsSuccess);
        Assert.False(await _service.Existe(devolucion.DevolucionId));

        await using var verificar = _factory.CreateDbContext();
        Assert.NotNull(await verificar.Facturas.FindAsync(1));
        Assert.NotNull(await verificar.Proveedores.FindAsync(1));
    }

    [Fact]
    public async Task Eliminar_DevolucionInexistente_RetornaFailure()
    {
        var result = await _service.Eliminar(9999);

        Assert.False(result.IsSuccess);
    }
}
