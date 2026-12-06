using CuentasPorPagar.Data.Models;
using CuentasPorPagar.Services;

namespace CuentasPorPagar.Test;

public class CierrePeriodoServiceTests
{
    private readonly TestContextFactory _factory;
    private readonly CierrePeriodoService _service;

    public CierrePeriodoServiceTests()
    {
        _factory = new TestContextFactory($"CierrePeriodoTests_{Guid.NewGuid()}");
        _service = new CierrePeriodoService(_factory);
    }

    [Fact]
    public async Task Guardar_NuevoCierre_GeneraNumeroAutomatico()
    {
        await _factory.SeedBaseAsync();
        var cierre = new CierrePeriodo
        {
            Periodo = "12/2026",
            FechaCierre = new DateOnly(2026, 12, 31),
            UsuarioId = 1,
            CantidadFacturasProcesadas = 5,
            Observaciones = "Cierre mensual sin novedades"
        };

        var result = await _service.Guardar(cierre);

        Assert.True(result.IsSuccess);
        Assert.Equal("CP-0001", cierre.NumeroCierre);
        Assert.True(cierre.CierrePeriodoId > 0);
    }

    [Fact]
    public async Task Guardar_CierreExistente_ActualizaObservaciones()
    {
        await _factory.SeedBaseAsync();
        var cierre = new CierrePeriodo
        {
            Periodo = "11/2026",
            FechaCierre = new DateOnly(2026, 11, 30),
            UsuarioId = 1,
            CantidadFacturasProcesadas = 3,
            Observaciones = "Observacion inicial"
        };
        await _service.Guardar(cierre);

        cierre.Observaciones = "Observacion actualizada";
        var result = await _service.Guardar(cierre);

        Assert.True(result.IsSuccess);
        var buscado = await _service.Buscar(cierre.CierrePeriodoId);
        Assert.Equal("Observacion actualizada", buscado.Value?.Observaciones);
    }

    [Fact]
    public async Task Buscar_CierreExistente_RetornaConUsuario()
    {
        await _factory.SeedBaseAsync();
        var cierre = new CierrePeriodo
        {
            Periodo = "12/2026",
            FechaCierre = new DateOnly(2026, 12, 31),
            UsuarioId = 1,
            CantidadFacturasProcesadas = 2,
            Observaciones = "Ok"
        };
        await _service.Guardar(cierre);

        var result = await _service.Buscar(cierre.CierrePeriodoId);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.NotNull(result.Value!.Usuario);
    }

    [Fact]
    public async Task Buscar_CierreInexistente_RetornaNull()
    {
        var result = await _service.Buscar(9999);

        Assert.True(result.IsSuccess);
        Assert.Null(result.Value);
    }

    [Fact]
    public async Task GetList_ConCriterio_RetornaFiltrados()
    {
        await _factory.SeedBaseAsync();
        await _service.Guardar(new CierrePeriodo
        {
            Periodo = "11/2026",
            FechaCierre = new DateOnly(2026, 11, 30),
            UsuarioId = 1,
            CantidadFacturasProcesadas = 4,
            Observaciones = "Noviembre"
        });
        await _service.Guardar(new CierrePeriodo
        {
            Periodo = "12/2026",
            FechaCierre = new DateOnly(2026, 12, 31),
            UsuarioId = 1,
            CantidadFacturasProcesadas = 8,
            Observaciones = "Diciembre"
        });

        var result = await _service.GetList(c => c.Periodo == "12/2026");

        Assert.True(result.IsSuccess);
        Assert.Single(result.Value!);
        Assert.Equal("Diciembre", result.Value![0].Observaciones);
    }

    [Fact]
    public async Task Eliminar_CierreExistente_EliminaCorrectamente()
    {
        await _factory.SeedBaseAsync();
        var cierre = new CierrePeriodo
        {
            Periodo = "12/2026",
            FechaCierre = new DateOnly(2026, 12, 31),
            UsuarioId = 1,
            CantidadFacturasProcesadas = 1,
            Observaciones = "Eliminar"
        };
        await _service.Guardar(cierre);

        var result = await _service.Eliminar(cierre.CierrePeriodoId);

        Assert.True(result.IsSuccess);
        Assert.False(await _service.Existe(cierre.CierrePeriodoId));
    }

    [Fact]
    public async Task Eliminar_CierreInexistente_RetornaFailure()
    {
        var result = await _service.Eliminar(9999);

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task ContarFacturasPorPeriodo_RetornaCantidadCorrecta()
    {
        await _factory.SeedBaseAsync();
        await using (var ctx = _factory.CreateDbContext())
        {
            ctx.Facturas.Add(new Facturas
            {
                NumFactura = 2001,
                ProveedorId = 1,
                Fecha = new DateOnly(2026, 12, 10),
                FechaVencimiento = new DateOnly(2027, 1, 10),
                Estado = "Pendiente"
            });
            await ctx.SaveChangesAsync();
        }

        var cantidad = await _service.ContarFacturasPorPeriodo(12, 2026);

        Assert.Equal(1, cantidad);
    }
}
