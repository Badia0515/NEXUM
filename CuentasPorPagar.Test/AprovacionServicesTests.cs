using CuentasPorPagar.Data.Models;
using CuentasPorPagar.Services;

namespace CuentasPorPagar.Test;

public class AprovacionServicesTests
{
    private readonly TestContextFactory _factory;
    private readonly AprovacionServices _service;

    public AprovacionServicesTests()
    {
        _factory = new TestContextFactory($"AprovacionTests_{Guid.NewGuid()}");
        _service = new AprovacionServices(_factory);
    }

    private async Task<int> SeedPagoAsync()
    {
        await _factory.SeedBaseAsync();
        await using var contexto = _factory.CreateDbContext();
        var pago = new Pagos
        {
            FacturaId = 1,
            FechaProgramada = new DateOnly(2026, 12, 1),
            Monto = 5000,
            TipoPago = "Transferencia",
            Referencia = "REF-001",
            Estado = "Por Aprobar"
        };
        contexto.pagos.Add(pago);
        await contexto.SaveChangesAsync();
        return pago.PagosId;
    }

    [Fact]
    public async Task Guardar_NuevaAprobacion_InsertaCorrectamente()
    {
        var pagoId = await SeedPagoAsync();
        var aprobacion = new Aprovaciones
        {
            PagoId = pagoId,
            UsuarioId = 1,
            FechaAprobacion = new DateOnly(2026, 12, 2),
            Estado = "Aprobada",
            Comentario = "Aprobado por gerente"
        };

        var result = await _service.Guardar(aprobacion);

        Assert.True(result.IsSuccess);
        Assert.True(aprobacion.AprovacionId > 0);
    }

    [Fact]
    public async Task Guardar_AprobacionExistente_ActualizaCorrectamente()
    {
        var pagoId = await SeedPagoAsync();
        var aprobacion = new Aprovaciones
        {
            PagoId = pagoId,
            UsuarioId = 1,
            FechaAprobacion = new DateOnly(2026, 12, 2),
            Estado = "Pendiente",
            Comentario = "Inicial"
        };
        await _service.Guardar(aprobacion);

        aprobacion.Estado = "Aprobada";
        aprobacion.Comentario = "Actualizado";
        var result = await _service.Guardar(aprobacion);

        Assert.True(result.IsSuccess);
        var buscada = await _service.Buscar(aprobacion.AprovacionId);
        Assert.Equal("Aprobada", buscada.Value?.Estado);
        Assert.Equal("Actualizado", buscada.Value?.Comentario);
    }

    [Fact]
    public async Task Buscar_AprobacionExistente_RetornaConNavegacion()
    {
        var pagoId = await SeedPagoAsync();
        var aprobacion = new Aprovaciones
        {
            PagoId = pagoId,
            UsuarioId = 1,
            FechaAprobacion = new DateOnly(2026, 12, 2),
            Estado = "Aprobada",
            Comentario = "Ok"
        };
        await _service.Guardar(aprobacion);

        var result = await _service.Buscar(aprobacion.AprovacionId);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.NotNull(result.Value!.Pago);
        Assert.NotNull(result.Value!.Usuario);
    }

    [Fact]
    public async Task Buscar_AprobacionInexistente_RetornaNull()
    {
        var result = await _service.Buscar(9999);

        Assert.True(result.IsSuccess);
        Assert.Null(result.Value);
    }

    [Fact]
    public async Task GetList_ConCriterio_RetornaFiltrados()
    {
        var pagoId = await SeedPagoAsync();
        await _service.Guardar(new Aprovaciones
        {
            PagoId = pagoId,
            UsuarioId = 1,
            FechaAprobacion = new DateOnly(2026, 12, 2),
            Estado = "Aprobada",
            Comentario = "Uno"
        });
        await _service.Guardar(new Aprovaciones
        {
            PagoId = pagoId,
            UsuarioId = 1,
            FechaAprobacion = new DateOnly(2026, 12, 3),
            Estado = "Rechazada",
            Comentario = "Dos"
        });

        var result = await _service.GetList(a => a.Estado == "Aprobada");

        Assert.True(result.IsSuccess);
        Assert.Single(result.Value!);
        Assert.Equal("Uno", result.Value![0].Comentario);
    }

    [Fact(Skip = "ExecuteDeleteAsync no es soportado por EF Core InMemory")]
    public async Task Eliminar_AprobacionExistente_EliminaCorrectamente()
    {
        var pagoId = await SeedPagoAsync();
        var aprobacion = new Aprovaciones
        {
            PagoId = pagoId,
            UsuarioId = 1,
            FechaAprobacion = new DateOnly(2026, 12, 2),
            Estado = "Aprobada",
            Comentario = "Ok"
        };
        await _service.Guardar(aprobacion);

        var result = await _service.Eliminar(aprobacion.AprovacionId);

        Assert.True(result.IsSuccess);
    }
}
