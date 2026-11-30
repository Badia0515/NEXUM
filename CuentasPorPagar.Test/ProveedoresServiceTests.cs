using CuentasPorPagar.Data.Models;
using CuentasPorPagar.Services;

namespace CuentasPorPagar.Test;

public class ProveedoresServiceTests
{
    private readonly TestContextFactory _factory;
    private readonly ProveedoresService _service;

    public ProveedoresServiceTests()
    {
        _factory = new TestContextFactory($"ProveedoresTests_{Guid.NewGuid()}");
        _service = new ProveedoresService(_factory);
    }

    // ─── Existe ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Existe_ProveedorExistente_RetornaTrue()
    {
        await _factory.SeedBaseAsync();
        var existe = await _service.Existe(1);
        Assert.True(existe);
    }

    [Fact]
    public async Task Existe_ProveedorInexistente_RetornaFalse()
    {
        var existe = await _service.Existe(9999);
        Assert.False(existe);
    }

    // ─── Buscar ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Buscar_ProveedorExistente_RetornaProveedor()
    {
        await _factory.SeedBaseAsync();
        var result = await _service.Buscar(1);

        Assert.NotNull(result.Value);
        Assert.Equal(1, result.Value!.ProveedorId);
        Assert.Equal("Proveedor Test", result.Value.Nombre);
    }

    [Fact]
    public async Task Buscar_ProveedorInexistente_RetornaNull()
    {
        var result = await _service.Buscar(9999);
        Assert.Null(result.Value);
    }

    // ─── Guardar (Insertar) ──────────────────────────────────────────────────────

    [Fact]
    public async Task Guardar_NuevoProveedor_InsertaCorrectamente()
    {
        var proveedor = new Proveedores
        {
            ProveedorId = 0,
            Nombre = "Nuevo Proveedor SA",
            Rnc = "131-00009-9",
            Telefono = "809-555-1234",
            Direccion = "Av. Principal #5",
            Balance = 0,
            Estado = true,
            detalle = new List<ProveedorDetalle>()
        };

        var result = await _service.Guardar(proveedor);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Guardar_NuevoProveedor_SeEncuentraEnBD()
    {
        var proveedor = new Proveedores
        {
            ProveedorId = 0,
            Nombre = "Proveedor Verificable",
            Rnc = "222-00001-1",
            Telefono = "809-000-0002",
            Direccion = "Calle 2 #10",
            Balance = 500,
            Estado = true,
            detalle = new List<ProveedorDetalle>()
        };

        await _service.Guardar(proveedor);

        var ctx = _factory.CreateDbContext();
        var guardado = ctx.Proveedores.FirstOrDefault(p => p.Nombre == "Proveedor Verificable");
        Assert.NotNull(guardado);
        Assert.Equal(500, guardado!.Balance);
    }

    // ─── Eliminar ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Eliminar_ProveedorExistente_RetornaSuccess()
    {
        await _factory.SeedBaseAsync();
        var result = await _service.Eliminar(1);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Eliminar_ProveedorInexistente_RetornaFailure()
    {
        var result = await _service.Eliminar(9999);

        Assert.False(result.IsSuccess);
        Assert.Contains("NoEncontrado", result.Error!.Code);
    }

    // ─── GetList ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetList_TodosLosProveedores_RetornaLista()
    {
        await _factory.SeedBaseAsync();
        var result = await _service.GetList(p => true);

        Assert.True(result.IsSuccess);
        Assert.NotEmpty(result.Value!);
    }

    [Fact]
    public async Task GetList_FiltradoPorEstado_RetornaActivos()
    {
        await _factory.SeedBaseAsync();
        var result = await _service.GetList(p => p.Estado == true);

        Assert.True(result.IsSuccess);
        Assert.All(result.Value!, p => Assert.True(p.Estado));
    }

    // ─── Listar ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Listar_TodosLosProveedores_RetornaLista()
    {
        await _factory.SeedBaseAsync();
        var lista = await _service.Listar(p => true);

        Assert.NotEmpty(lista);
    }
}
