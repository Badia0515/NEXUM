using CuentasPorPagar.Data.Models;
using CuentasPorPagar.Services;

namespace CuentasPorPagar.Test;

public class FacturaServicesTests
{
    private readonly TestContextFactory _factory;
    private readonly FacturaServices _service;

    public FacturaServicesTests()
    {
        _factory = new TestContextFactory($"FacturaTests_{Guid.NewGuid()}");
        _service = new FacturaServices(_factory);
    }

    // ─── Existe ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Existe_FacturaExistente_RetornaTrue()
    {
        await _factory.SeedBaseAsync();
        var existe = await _service.Existe(1);
        Assert.True(existe);
    }

    [Fact]
    public async Task Existe_FacturaInexistente_RetornaFalse()
    {
        var existe = await _service.Existe(9999);
        Assert.False(existe);
    }

    // ─── Buscar ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Buscar_FacturaExistente_RetornaFactura()
    {
        await _factory.SeedBaseAsync();
        var result = await _service.Buscar(1);

        Assert.NotNull(result.Value);
        Assert.Equal(1, result.Value!.FacturasId);
    }

    [Fact]
    public async Task Buscar_FacturaInexistente_RetornaNull()
    {
        var result = await _service.Buscar(9999);
        Assert.Null(result.Value);
    }

    // ─── Guardar (Insertar) ──────────────────────────────────────────────────────

    [Fact]
    public async Task Guardar_NuevaFacturaSinDetalles_InsertaCorrectamente()
    {
        // Seed proveedor primero (AfectarProveedor necesita que exista)
        await _factory.SeedBaseAsync();

        var factura = new Facturas
        {
            FacturasId = 0,
            NumFactura = 2001,
            ProveedorId = 1,
            Fecha = DateOnly.FromDateTime(DateTime.Today),
            FechaVencimiento = DateOnly.FromDateTime(DateTime.Today.AddDays(30)),
            Estado = "Pendiente",
            Detalles = new List<FacturaDetalle>()   // sin detalles => AfectarProveedor no hace nada
        };

        var result = await _service.Guardar(factura);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Guardar_NuevaFacturaConDetalle_AfectaBalanceProveedor()
    {
        await _factory.SeedBaseAsync();

        var factura = new Facturas
        {
            FacturasId = 0,
            NumFactura = 3001,
            ProveedorId = 1,
            Fecha = DateOnly.FromDateTime(DateTime.Today),
            FechaVencimiento = DateOnly.FromDateTime(DateTime.Today.AddDays(60)),
            Estado = "Pendiente",
            Detalles = new List<FacturaDetalle>
            {
                new FacturaDetalle
                {
                    ProveedorId = 1,
                    Concepto = "Servicio de Prueba",
                    Precio = 1500.00
                }
            }
        };

        var balanceAntes = (await _factory.CreateDbContext().Proveedores.FindAsync(1))!.Balance;

        await _service.Guardar(factura);

        var ctx = _factory.CreateDbContext();
        var proveedor = await ctx.Proveedores.FindAsync(1);
        Assert.True(proveedor!.Balance > balanceAntes);
    }

    // ─── Eliminar ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Eliminar_FacturaExistente_RetornaSuccess()
    {
        await _factory.SeedBaseAsync();
        var result = await _service.Eliminar(1);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Eliminar_FacturaInexistente_RetornaFailure()
    {
        var result = await _service.Eliminar(9999);

        Assert.False(result.IsSuccess);
        Assert.Contains("NoEncontrada", result.Error!.Code);
    }

    // ─── GetList ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetList_TodasLasFacturas_RetornaLista()
    {
        await _factory.SeedBaseAsync();
        var result = await _service.GetList(f => true);

        Assert.True(result.IsSuccess);
        Assert.NotEmpty(result.Value!);
    }

    [Fact]
    public async Task GetList_FiltradoPorEstado_RetornaCorrectamente()
    {
        await _factory.SeedBaseAsync();
        var result = await _service.GetList(f => f.Estado == "Pendiente");

        Assert.True(result.IsSuccess);
        Assert.All(result.Value!, f => Assert.Equal("Pendiente", f.Estado));
    }

    // ─── Listar ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Listar_TodasLasFacturas_RetornaLista()
    {
        await _factory.SeedBaseAsync();
        var lista = await _service.Listar(f => true);

        Assert.NotEmpty(lista);
    }
}
