using CuentasPorPagar.Data.Models;
using CuentasPorPagar.Services;

namespace CuentasPorPagar.Test;

public class FacturaServicesTests
{
    private static readonly DateOnly FechaBase = new(2026, 11, 29);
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
        // Arrange
        await _factory.SeedBaseAsync();

        // Act
        var existe = await _service.Existe(1);

        // Assert
        Assert.True(existe);
    }

    [Fact]
    public async Task Existe_FacturaInexistente_RetornaFalse()
    {
        // Arrange
        int facturaInexistenteId = 9999;

        // Act
        var existe = await _service.Existe(facturaInexistenteId);

        // Assert
        Assert.False(existe);
    }

    // ─── Buscar ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Buscar_FacturaExistente_RetornaFactura()
    {
        // Arrange
        await _factory.SeedBaseAsync();

        // Act
        var result = await _service.Buscar(1);

        // Assert
        Assert.NotNull(result.Value);
        Assert.Equal(1, result.Value!.FacturasId);
    }

    [Fact]
    public async Task Buscar_FacturaInexistente_RetornaNull()
    {
        // Arrange
        int facturaInexistenteId = 9999;

        // Act
        var result = await _service.Buscar(facturaInexistenteId);

        // Assert
        Assert.Null(result.Value);
    }

    // ─── Guardar (Insertar) ──────────────────────────────────────────────────────

    [Fact]
    public async Task Guardar_NuevaFacturaSinDetalles_InsertaCorrectamente()
    {
        // Arrange
        await _factory.SeedBaseAsync();
        var factura = new Facturas
        {
            FacturasId = 0,
            NumFactura = 2001,
            ProveedorId = 1,
            Fecha = FechaBase,
            FechaVencimiento = FechaBase.AddDays(30),
            Estado = "Pendiente",
            Detalles = new List<FacturaDetalle>()
        };

        // Act
        var result = await _service.Guardar(factura);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Guardar_NuevaFacturaConDetalle_AfectaBalanceProveedor()
    {
        // Arrange
        await _factory.SeedBaseAsync();
        var factura = new Facturas
        {
            FacturasId = 0,
            NumFactura = 3001,
            ProveedorId = 1,
            Fecha = FechaBase,
            FechaVencimiento = FechaBase.AddDays(60),
            Estado = "Pendiente",
            Detalles = new List<FacturaDetalle>
            {
                new FacturaDetalle
                {
                    ProveedorId = 1,
                    Descripcion = "Servicio de Prueba",
                    Cantidad = 1,
                    Precio = 1500.00
                }
            }
        };
        var balanceAntes = (await _factory.CreateDbContext().Proveedores.FindAsync(1))!.Balance;

        // Act
        await _service.Guardar(factura);

        // Assert
        await using var ctx = _factory.CreateDbContext();
        var proveedor = await ctx.Proveedores.FindAsync(1);
        Assert.True(proveedor!.Balance > balanceAntes);
        Assert.Equal(balanceAntes + 1500.00, proveedor.Balance);
    }

    [Theory]
    [InlineData(500.00)]
    [InlineData(1250.50)]
    [InlineData(3000.00)]
    public async Task Guardar_NuevaFacturaConDistintosPrecios_IncrementaBalanceExacto(double precio)
    {
        // Arrange
        await _factory.SeedBaseAsync();
        var factura = new Facturas
        {
            FacturasId = 0,
            NumFactura = 4001,
            ProveedorId = 1,
            Fecha = FechaBase,
            FechaVencimiento = FechaBase.AddDays(30),
            Estado = "Pendiente",
            Detalles = new List<FacturaDetalle>
            {
                new FacturaDetalle
                {
                    ProveedorId = 1,
                    Descripcion = "Producto de Prueba",
                    Cantidad = 1,
                    Precio = precio
                }
            }
        };
        var balanceAntes = (await _factory.CreateDbContext().Proveedores.FindAsync(1))!.Balance;

        // Act
        var result = await _service.Guardar(factura);

        // Assert
        Assert.True(result.IsSuccess);
        await using var ctx = _factory.CreateDbContext();
        var proveedor = await ctx.Proveedores.FindAsync(1);
        Assert.Equal(balanceAntes + precio, proveedor!.Balance);
    }

    [Fact]
    public async Task Guardar_DetalleConProveedorInexistente_LanzaInvalidOperationException()
    {
        // Arrange
        var factura = new Facturas
        {
            FacturasId = 0,
            NumFactura = 5001,
            ProveedorId = 9999,
            Fecha = FechaBase,
            FechaVencimiento = FechaBase.AddDays(30),
            Estado = "Pendiente",
            Detalles = new List<FacturaDetalle>
            {
                new FacturaDetalle
                {
                    ProveedorId = 9999,
                    Descripcion = "Detalle sin proveedor",
                    Cantidad = 1,
                    Precio = 100.00
                }
            }
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.Guardar(factura));
    }

    // ─── Eliminar ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Eliminar_FacturaExistente_RetornaSuccess()
    {
        // Arrange
        await _factory.SeedBaseAsync();

        // Act
        var result = await _service.Eliminar(1);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Eliminar_FacturaInexistente_RetornaFailure()
    {
        // Arrange
        int facturaInexistenteId = 9999;

        // Act
        var result = await _service.Eliminar(facturaInexistenteId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("NoEncontrada", result.Error!.Code);
    }

    // ─── GetList ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetList_TodasLasFacturas_RetornaLista()
    {
        // Arrange
        await _factory.SeedBaseAsync();

        // Act
        var result = await _service.GetList(f => true);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotEmpty(result.Value!);
    }

    [Fact]
    public async Task GetList_FiltradoPorEstado_RetornaCorrectamente()
    {
        // Arrange
        await _factory.SeedBaseAsync();

        // Act
        var result = await _service.GetList(f => f.Estado == "Pendiente");

        // Assert
        Assert.True(result.IsSuccess);
        Assert.All(result.Value!, f => Assert.Equal("Pendiente", f.Estado));
    }

    // ─── Listar ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Listar_TodasLasFacturas_RetornaLista()
    {
        // Arrange
        await _factory.SeedBaseAsync();

        // Act
        var lista = await _service.Listar(f => true);

        // Assert
        Assert.NotEmpty(lista);
    }
}
