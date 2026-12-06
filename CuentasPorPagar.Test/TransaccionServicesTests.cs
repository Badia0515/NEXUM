using CuentasPorPagar.Data.Models;
using CuentasPorPagar.Services;

namespace CuentasPorPagar.Test;

public class TransaccionServicesTests
{
    private readonly TestContextFactory _factory;
    private readonly TransaccionServices _service;

    public TransaccionServicesTests()
    {
        _factory = new TestContextFactory($"TransaccionTests_{Guid.NewGuid()}");
        _service = new TransaccionServices(_factory);
    }

    private async Task<int> SeedPagoAsync()
    {
        await _factory.SeedBaseAsync();
        await using var contexto = _factory.CreateDbContext();
        var pago = new Pagos
        {
            FacturaId = 1,
            FechaProgramada = new DateOnly(2026, 12, 1),
            Monto = 2500,
            TipoPago = "Cheque",
            Referencia = "CHK-100",
            Estado = "Por Aprobar"
        };
        contexto.pagos.Add(pago);
        await contexto.SaveChangesAsync();
        return pago.PagosId;
    }

    [Fact]
    public async Task Insertar_NuevaTransaccion_RetornaTrue()
    {
        var pagoId = await SeedPagoAsync();
        var transaccion = new Transacciones
        {
            PagoId = pagoId,
            UsuarioId = 1,
            Accion = "Pago Programado",
            Fecha = new DateOnly(2026, 12, 1),
            Detalle = "Programacion inicial"
        };

        var resultado = await _service.Insertar(transaccion);

        Assert.True(resultado);
        Assert.True(transaccion.TransaccionId > 0);
    }

    [Fact]
    public async Task Guardar_TransaccionExistente_ActualizaDetalle()
    {
        var pagoId = await SeedPagoAsync();
        var transaccion = new Transacciones
        {
            PagoId = pagoId,
            UsuarioId = 1,
            Accion = "Pago Programado",
            Fecha = new DateOnly(2026, 12, 1),
            Detalle = "Original"
        };
        await _service.Guardar(transaccion);

        transaccion.Detalle = "Actualizado";
        var result = await _service.Guardar(transaccion);

        Assert.True(result.IsSuccess);
        var buscada = await _service.Buscar(transaccion.TransaccionId);
        Assert.Equal("Actualizado", buscada.Value?.Detalle);
    }

    [Fact]
    public async Task Existe_TransaccionExistente_RetornaTrue()
    {
        var pagoId = await SeedPagoAsync();
        var transaccion = new Transacciones
        {
            PagoId = pagoId,
            UsuarioId = 1,
            Accion = "Pago Aprobado",
            Fecha = new DateOnly(2026, 12, 2),
            Detalle = "Aprobado"
        };
        await _service.Insertar(transaccion);

        Assert.True(await _service.Existe(transaccion.TransaccionId));
        Assert.False(await _service.Existe(9999));
    }

    [Fact]
    public async Task Buscar_TransaccionExistente_RetornaConNavegacion()
    {
        var pagoId = await SeedPagoAsync();
        var transaccion = new Transacciones
        {
            PagoId = pagoId,
            UsuarioId = 1,
            Accion = "Pago Emitido",
            Fecha = new DateOnly(2026, 12, 3),
            Detalle = "Emitido"
        };
        await _service.Insertar(transaccion);

        var result = await _service.Buscar(transaccion.TransaccionId);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.NotNull(result.Value!.Pago);
        Assert.NotNull(result.Value!.Usuario);
    }

    [Fact]
    public async Task RegistrarMovimiento_DatosValidos_CreaTransaccion()
    {
        var pagoId = await SeedPagoAsync();

        var result = await _service.RegistrarMovimiento(pagoId, 1, "Pago Aprobado", "Aprobacion de prueba");

        Assert.True(result.IsSuccess);
        var lista = await _service.GetList(t => t.PagoId == pagoId);
        Assert.Single(lista.Value!);
        Assert.Equal("Pago Aprobado", lista.Value![0].Accion);
    }

    [Fact]
    public async Task GetList_ConCriterio_RetornaFiltradas()
    {
        var pagoId = await SeedPagoAsync();
        await _service.RegistrarMovimiento(pagoId, 1, "Pago Programado", "Uno");
        await _service.RegistrarMovimiento(pagoId, 1, "Pago Rechazado", "Dos");

        var result = await _service.GetList(t => t.Accion == "Pago Rechazado");

        Assert.True(result.IsSuccess);
        Assert.Single(result.Value!);
        Assert.Equal("Dos", result.Value![0].Detalle);
    }

    [Fact(Skip = "ExecuteDeleteAsync no es soportado por EF Core InMemory")]
    public async Task Eliminar_TransaccionExistente_EliminaCorrectamente()
    {
        var pagoId = await SeedPagoAsync();
        var transaccion = new Transacciones
        {
            PagoId = pagoId,
            UsuarioId = 1,
            Accion = "Pago Programado",
            Fecha = new DateOnly(2026, 12, 1),
            Detalle = "Test"
        };
        await _service.Insertar(transaccion);

        var result = await _service.Eliminar(transaccion.TransaccionId);

        Assert.True(result.IsSuccess);
    }
}
