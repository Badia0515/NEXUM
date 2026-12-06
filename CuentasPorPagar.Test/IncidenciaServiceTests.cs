using CuentasPorPagar.Data.Models;
using CuentasPorPagar.Services;

namespace CuentasPorPagar.Test;

public class IncidenciaServiceTests
{
    private readonly TestContextFactory _factory;
    private readonly IncidenciaService _service;

    public IncidenciaServiceTests()
    {
        _factory = new TestContextFactory($"IncidenciaTests_{Guid.NewGuid()}");
        _service = new IncidenciaService(_factory);
    }

    [Fact]
    public async Task Guardar_NuevaIncidencia_InsertaConEstadoPendiente()
    {
        await _factory.SeedBaseAsync();
        var incidencia = new Incidencia
        {
            UsuarioId = 1,
            EmpleadoAsignadoId = 1,
            FacturasId = 1,
            TipoIncidencia = "Error en Factura",
            Descripcion = "Monto incorrecto",
            FechaRegistro = new DateOnly(2026, 12, 5),
            Observaciones = "Revisar detalle"
        };

        var result = await _service.Guardar(incidencia);

        Assert.True(result.IsSuccess);
        Assert.True(incidencia.IncidenciaId > 0);
        Assert.Equal("Pendiente", incidencia.EstadoRevision);
    }

    [Fact]
    public async Task Guardar_IncidenciaExistente_ActualizaCorrectamente()
    {
        await _factory.SeedBaseAsync();
        var incidencia = new Incidencia
        {
            UsuarioId = 1,
            EmpleadoAsignadoId = 1,
            TipoIncidencia = "Error en Factura",
            Descripcion = "Inicial",
            FechaRegistro = new DateOnly(2026, 12, 5),
            Observaciones = "Obs"
        };
        await _service.Guardar(incidencia);

        incidencia.Descripcion = "Actualizada";
        var result = await _service.Guardar(incidencia);

        Assert.True(result.IsSuccess);
        var buscada = await _service.Buscar(incidencia.IncidenciaId);
        Assert.Equal("Actualizada", buscada.Value?.Descripcion);
    }

    [Fact]
    public async Task Buscar_IncidenciaExistente_RetornaConRelaciones()
    {
        await _factory.SeedBaseAsync();
        var incidencia = new Incidencia
        {
            UsuarioId = 1,
            EmpleadoAsignadoId = 1,
            FacturasId = 1,
            TipoIncidencia = "Diferencia de Monto",
            Descripcion = "Detalle",
            FechaRegistro = new DateOnly(2026, 12, 5),
            Observaciones = "Obs"
        };
        await _service.Guardar(incidencia);

        var result = await _service.Buscar(incidencia.IncidenciaId);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.NotNull(result.Value!.Usuario);
        Assert.NotNull(result.Value!.EmpleadoAsignado);
        Assert.NotNull(result.Value!.Factura);
    }

    [Fact]
    public async Task ResponderEmpleado_RespuestaValida_ActualizaRespuestaYEstado()
    {
        await _factory.SeedBaseAsync();
        var incidencia = new Incidencia
        {
            UsuarioId = 1,
            EmpleadoAsignadoId = 1,
            TipoIncidencia = "Error en Factura",
            Descripcion = "Revisar",
            FechaRegistro = new DateOnly(2026, 12, 5),
            Observaciones = "Obs"
        };
        await _service.Guardar(incidencia);

        var result = await _service.ResponderEmpleado(incidencia.IncidenciaId, "Factura corregida correctamente.");

        Assert.True(result.IsSuccess);
        var buscada = await _service.Buscar(incidencia.IncidenciaId);
        Assert.Equal("Corregida", buscada.Value?.EstadoRevision);
        Assert.Equal("Factura corregida correctamente.", buscada.Value?.RespuestaEmpleado);
        Assert.NotNull(buscada.Value?.FechaRespuesta);
    }

    [Fact]
    public async Task ResponderEmpleado_RespuestaVacia_RetornaFailure()
    {
        await _factory.SeedBaseAsync();
        var incidencia = new Incidencia
        {
            UsuarioId = 1,
            EmpleadoAsignadoId = 1,
            TipoIncidencia = "Otro",
            Descripcion = "Desc",
            FechaRegistro = new DateOnly(2026, 12, 5),
            Observaciones = "Obs"
        };
        await _service.Guardar(incidencia);

        var result = await _service.ResponderEmpleado(incidencia.IncidenciaId, "   ");

        Assert.False(result.IsSuccess);
    }

    [Fact]
    public async Task CambiarEstadoRevision_EstadoValido_ActualizaCorrectamente()
    {
        await _factory.SeedBaseAsync();
        var incidencia = new Incidencia
        {
            UsuarioId = 1,
            EmpleadoAsignadoId = 1,
            TipoIncidencia = "Otro",
            Descripcion = "Desc",
            FechaRegistro = new DateOnly(2026, 12, 5),
            Observaciones = "Obs"
        };
        await _service.Guardar(incidencia);

        var result = await _service.CambiarEstadoRevision(incidencia.IncidenciaId, "Revisada");

        Assert.True(result.IsSuccess);
        var buscada = await _service.Buscar(incidencia.IncidenciaId);
        Assert.Equal("Revisada", buscada.Value?.EstadoRevision);
    }

    [Fact]
    public async Task Eliminar_IncidenciaExistente_EliminaCorrectamente()
    {
        await _factory.SeedBaseAsync();
        var incidencia = new Incidencia
        {
            UsuarioId = 1,
            EmpleadoAsignadoId = 1,
            TipoIncidencia = "Otro",
            Descripcion = "Desc",
            FechaRegistro = new DateOnly(2026, 12, 5),
            Observaciones = "Obs"
        };
        await _service.Guardar(incidencia);

        var result = await _service.Eliminar(incidencia.IncidenciaId);

        Assert.True(result.IsSuccess);
        Assert.False(await _service.Existe(incidencia.IncidenciaId));
    }

    [Fact]
    public async Task Eliminar_IncidenciaInexistente_RetornaFailure()
    {
        var result = await _service.Eliminar(9999);

        Assert.False(result.IsSuccess);
    }
}
