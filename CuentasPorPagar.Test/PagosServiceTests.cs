using CuentasPorPagar.Data.Models;
using CuentasPorPagar.Services;

namespace CuentasPorPagar.Test;

public class PagosServiceTests
{
    private readonly TestContextFactory _factory;
    private readonly PagosService _service;

    public PagosServiceTests()
    {
        _factory = new TestContextFactory($"PagosTests_{Guid.NewGuid()}");
        _service = new PagosService(_factory);
    }

    [Fact]
    public async Task Guardar_NuevoPago_InsertaYRegistraTransaccion()
    {
        await _factory.SeedBaseAsync();
        var pago = new Pagos
        {
            FacturaId = 1,
            FechaProgramada = new DateOnly(2026, 12, 5),
            Monto = 3000,
            TipoPago = "Transferencia",
            Referencia = "TRX-001",
            Estado = "Por Aprobar"
        };

        var result = await _service.Guardar(pago, usuarioId: 1);

        Assert.True(result.IsSuccess);
        Assert.True(pago.PagosId > 0);

        await using var ctx = _factory.CreateDbContext();
        Assert.True(ctx.transacciones.Any(t => t.PagoId == pago.PagosId));
    }

    [Fact]
    public async Task Guardar_PagoExistente_ActualizaCorrectamente()
    {
        await _factory.SeedBaseAsync();
        var pago = new Pagos
        {
            FacturaId = 1,
            FechaProgramada = new DateOnly(2026, 12, 5),
            Monto = 3000,
            TipoPago = "Transferencia",
            Referencia = "TRX-001",
            Estado = "Por Aprobar"
        };
        await _service.Guardar(pago);

        pago.Referencia = "TRX-999";
        var result = await _service.Guardar(pago);

        Assert.True(result.IsSuccess);
        var buscado = await _service.Buscar(pago.PagosId);
        Assert.Equal("TRX-999", buscado.Value?.Referencia);
    }

    [Fact]
    public async Task CambiarEstado_Aprobada_MarcaFacturaPagada()
    {
        await _factory.SeedBaseAsync();
        var pago = new Pagos
        {
            FacturaId = 1,
            FechaProgramada = new DateOnly(2026, 12, 5),
            Monto = 4500,
            TipoPago = "Cheque",
            Referencia = "CHK-01",
            Estado = "Por Aprobar"
        };
        await _service.Guardar(pago);

        var cambiado = await _service.CambiarEstado(pago.PagosId, "Aprobada", usuarioId: 1);

        Assert.True(cambiado);
        await using var ctx = _factory.CreateDbContext();
        var pagoBd = await ctx.pagos.FindAsync(pago.PagosId);
        var facturaBd = await ctx.Facturas.FindAsync(1);
        Assert.Equal("Aprobada", pagoBd!.Estado);
        Assert.Equal("Pagada", facturaBd!.Estado);
    }

    [Fact]
    public async Task CambiarEstado_RetornadoAPorAprobar_RevierteFacturaAPendiente()
    {
        await _factory.SeedBaseAsync();
        var pago = new Pagos
        {
            FacturaId = 1,
            FechaProgramada = new DateOnly(2026, 12, 5),
            Monto = 4500,
            TipoPago = "Cheque",
            Referencia = "CHK-01",
            Estado = "Por Aprobar"
        };
        await _service.Guardar(pago);
        await _service.CambiarEstado(pago.PagosId, "Aprobada", usuarioId: 1);

        var retornado = await _service.CambiarEstado(pago.PagosId, "Por Aprobar", usuarioId: 1);

        Assert.True(retornado);
        await using var ctx = _factory.CreateDbContext();
        var pagoBd = await ctx.pagos.FindAsync(pago.PagosId);
        var facturaBd = await ctx.Facturas.FindAsync(1);
        Assert.Equal("Por Aprobar", pagoBd!.Estado);
        Assert.Equal("Pendiente", facturaBd!.Estado);
    }

    [Fact]
    public async Task CambiarEstado_PagoInexistente_RetornaFalse()
    {
        var resultado = await _service.CambiarEstado(9999, "Aprobada");

        Assert.False(resultado);
    }

    [Fact]
    public async Task GetList_ConCriterio_RetornaFiltradosConFacturaYProveedor()
    {
        await _factory.SeedBaseAsync();
        await _service.Guardar(new Pagos
        {
            FacturaId = 1,
            FechaProgramada = new DateOnly(2026, 12, 5),
            Monto = 1000,
            TipoPago = "Efectivo",
            Referencia = "EF-1",
            Estado = "Por Aprobar"
        });

        var result = await _service.GetList(p => p.Estado == "Por Aprobar");

        Assert.True(result.IsSuccess);
        Assert.Single(result.Value!);
        Assert.NotNull(result.Value![0].Factura);
        Assert.NotNull(result.Value![0].Factura!.Proveedor);
    }

    [Fact(Skip = "ExecuteDeleteAsync no es soportado por EF Core InMemory")]
    public async Task Eliminar_PagoExistente_EliminaCorrectamente()
    {
        await _factory.SeedBaseAsync();
        var pago = new Pagos
        {
            FacturaId = 1,
            FechaProgramada = new DateOnly(2026, 12, 5),
            Monto = 1000,
            TipoPago = "Efectivo",
            Referencia = "EF-1",
            Estado = "Por Aprobar"
        };
        await _service.Guardar(pago);

        var result = await _service.Eliminar(pago.PagosId);

        Assert.True(result.IsSuccess);
    }
}
