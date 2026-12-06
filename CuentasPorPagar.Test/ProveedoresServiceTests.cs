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
        // Arrange
        await _factory.SeedBaseAsync();

        // Act
        var existe = await _service.Existe(1);

        // Assert
        Assert.True(existe);
    }

    [Fact]
    public async Task Existe_ProveedorInexistente_RetornaFalse()
    {
        // Arrange
        int proveedorInexistenteId = 9999;

        // Act
        var existe = await _service.Existe(proveedorInexistenteId);

        // Assert
        Assert.False(existe);
    }

    // ─── Buscar ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Buscar_ProveedorExistente_RetornaProveedor()
    {
        // Arrange
        await _factory.SeedBaseAsync();

        // Act
        var result = await _service.Buscar(1);

        // Assert
        Assert.NotNull(result.Value);
        Assert.Equal(1, result.Value!.ProveedorId);
        Assert.Equal("Proveedor Test", result.Value.Nombre);
    }

    [Fact]
    public async Task Buscar_ProveedorInexistente_RetornaNull()
    {
        // Arrange
        int proveedorInexistenteId = 9999;

        // Act
        var result = await _service.Buscar(proveedorInexistenteId);

        // Assert
        Assert.Null(result.Value);
    }

    // ─── Guardar (Insertar) ──────────────────────────────────────────────────────

    [Fact]
    public async Task Guardar_NuevoProveedor_InsertaCorrectamente()
    {
        // Arrange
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

        // Act
        var result = await _service.Guardar(proveedor);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Theory]
    [InlineData("Proveedor Alfa", "101-11111-1", 0)]
    [InlineData("Proveedor Beta", "222-00001-1", 500)]
    [InlineData("Proveedor Gamma", "333-00002-2", 1250.75)]
    public async Task Guardar_VariosProveedoresValidos_SeEncuentranEnBD(string nombre, string rnc, double balance)
    {
        // Arrange
        var proveedor = new Proveedores
        {
            ProveedorId = 0,
            Nombre = nombre,
            Rnc = rnc,
            Telefono = "809-000-0002",
            Direccion = "Calle 2 #10",
            Balance = balance,
            Estado = true,
            detalle = new List<ProveedorDetalle>()
        };

        // Act
        var result = await _service.Guardar(proveedor);

        // Assert
        Assert.True(result.IsSuccess);
        await using var ctx = _factory.CreateDbContext();
        var guardado = ctx.Proveedores.FirstOrDefault(p => p.Nombre == nombre);
        Assert.NotNull(guardado);
        Assert.Equal(balance, guardado!.Balance);
    }

    // ─── Eliminar ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Eliminar_ProveedorExistente_RetornaSuccess()
    {
        // Arrange
        var proveedor = new Proveedores
        {
            Nombre = "Proveedor Sin Facturas",
            Rnc = "101-99999-9",
            Telefono = "809-999-9999",
            Direccion = "Calle Libre #9",
            Balance = 0,
            Estado = true
        };
        await _service.Guardar(proveedor);

        // Act
        var result = await _service.Eliminar(proveedor.ProveedorId);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Eliminar_ProveedorInexistente_RetornaFailure()
    {
        // Arrange
        int proveedorInexistenteId = 9999;

        // Act
        var result = await _service.Eliminar(proveedorInexistenteId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("NoEncontrado", result.Error!.Code);
    }

    // ─── GetList ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetList_TodosLosProveedores_RetornaLista()
    {
        // Arrange
        await _factory.SeedBaseAsync();

        // Act
        var result = await _service.GetList(p => true);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotEmpty(result.Value!);
    }

    [Fact]
    public async Task GetList_FiltradoPorEstado_RetornaActivos()
    {
        // Arrange
        await _factory.SeedBaseAsync();

        // Act
        var result = await _service.GetList(p => p.Estado == true);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.All(result.Value!, p => Assert.True(p.Estado));
    }

    // ─── Listar ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Listar_TodosLosProveedores_RetornaLista()
    {
        // Arrange
        await _factory.SeedBaseAsync();

        // Act
        var lista = await _service.Listar(p => true);

        // Assert
        Assert.NotEmpty(lista);
    }
}
