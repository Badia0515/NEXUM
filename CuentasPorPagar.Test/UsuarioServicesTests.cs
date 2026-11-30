using CuentasPorPagar.Data.Models;
using CuentasPorPagar.Services;

namespace CuentasPorPagar.Test;

public class UsuarioServicesTests
{
    private readonly TestContextFactory _factory;
    private readonly UsuarioServices _service;

    public UsuarioServicesTests()
    {
        _factory = new TestContextFactory($"UsuarioTests_{Guid.NewGuid()}");
        _service = new UsuarioServices(_factory);
    }

    // ─── Insertar ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Insertar_NuevoUsuario_RetornaTrue()
    {
        // Arrange
        var usuario = new Usuarios
        {
            UsuarioId = 0,
            Nombre = "Juan",
            Apellido = "Perez",
            Email = "juan@test.com",
            Password = "clave123",
            Rol = "Empleado"
        };

        // Act
        var resultado = await _service.Insertar(usuario);

        // Assert
        Assert.True(resultado);
    }

    [Fact]
    public async Task Insertar_EmailDuplicado_RetornaFalse()
    {
        // Arrange
        var usuario1 = new Usuarios
        {
            UsuarioId = 0,
            Nombre = "Juan",
            Apellido = "Perez",
            Email = "duplicado@test.com",
            Password = "clave123",
            Rol = "Empleado"
        };
        var usuario2 = new Usuarios
        {
            UsuarioId = 0,
            Nombre = "Maria",
            Apellido = "Lopez",
            Email = "duplicado@test.com",
            Password = "otraClave",
            Rol = "Gerente"
        };
        await _service.Insertar(usuario1);

        // Act
        var resultado = await _service.Insertar(usuario2);

        // Assert
        Assert.False(resultado);
    }

    [Fact]
    public async Task Insertar_HashearPassword_NoGuardaTextoPlano()
    {
        // Arrange
        var usuario = new Usuarios
        {
            UsuarioId = 0,
            Nombre = "Ana",
            Apellido = "Gomez",
            Email = "ana@test.com",
            Password = "claveSecreta",
            Rol = "Empleado"
        };

        // Act
        await _service.Insertar(usuario);

        // Assert
        await using var ctx = _factory.CreateDbContext();
        var guardado = await ctx.Usuario.FindAsync(usuario.UsuarioId);
        Assert.NotNull(guardado);
        Assert.NotEqual("claveSecreta", guardado!.Password);
    }

    // ─── Existe ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Existe_UsuarioExistente_RetornaTrue()
    {
        // Arrange
        await _factory.SeedBaseAsync();

        // Act
        var existe = await _service.Existe(1);

        // Assert
        Assert.True(existe);
    }

    [Fact]
    public async Task Existe_UsuarioInexistente_RetornaFalse()
    {
        // Arrange
        int usuarioInexistenteId = 9999;

        // Act
        var existe = await _service.Existe(usuarioInexistenteId);

        // Assert
        Assert.False(existe);
    }

    // ─── Buscar ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Buscar_UsuarioExistente_RetornaUsuario()
    {
        // Arrange
        await _factory.SeedBaseAsync();

        // Act
        var result = await _service.Buscar(1);

        // Assert
        Assert.NotNull(result.Value);
        Assert.Equal(1, result.Value!.UsuarioId);
    }

    [Fact]
    public async Task Buscar_UsuarioInexistente_RetornaNull()
    {
        // Arrange
        int usuarioInexistenteId = 9999;

        // Act
        var result = await _service.Buscar(usuarioInexistenteId);

        // Assert
        Assert.Null(result.Value);
    }

    // ─── GetList ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetList_TodosLosUsuarios_RetornaLista()
    {
        // Arrange
        await _factory.SeedBaseAsync();

        // Act
        var result = await _service.GetList(u => true);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotEmpty(result.Value!);
    }

    [Fact]
    public async Task GetList_FiltradoPorRol_RetornaCorrectamente()
    {
        // Arrange
        await _factory.SeedBaseAsync();

        // Act
        var result = await _service.GetList(u => u.Rol == "Empleado");

        // Assert
        Assert.True(result.IsSuccess);
        Assert.All(result.Value!, u => Assert.Equal("Empleado", u.Rol));
    }

    // ─── ValidarCredenciales ────────────────────────────────────────────────────

    [Fact]
    public async Task ValidarCredenciales_ContrasenaCorrecta_RetornaUsuario()
    {
        // Arrange
        var usuario = new Usuarios
        {
            Nombre = "Carlos",
            Apellido = "Ruiz",
            Email = "carlos@test.com",
            Password = "mi_clave_segura",
            Rol = "Gerente"
        };
        await _service.Insertar(usuario);

        // Act
        var encontrado = await _service.ValidarCredencialesAsync("carlos@test.com", "mi_clave_segura");

        // Assert
        Assert.NotNull(encontrado);
        Assert.Equal("carlos@test.com", encontrado!.Email.ToLower());
    }

    [Fact]
    public async Task ValidarCredenciales_ContrasenaIncorrecta_RetornaNull()
    {
        // Arrange
        var usuario = new Usuarios
        {
            Nombre = "Luis",
            Apellido = "Torres",
            Email = "luis@test.com",
            Password = "clave_correcta",
            Rol = "Empleado"
        };
        await _service.Insertar(usuario);

        // Act
        var encontrado = await _service.ValidarCredencialesAsync("luis@test.com", "clave_incorrecta");

        // Assert
        Assert.Null(encontrado);
    }

    [Fact]
    public async Task ValidarCredenciales_EmailInexistente_RetornaNull()
    {
        // Arrange
        string emailInexistente = "noexiste@test.com";

        // Act
        var encontrado = await _service.ValidarCredencialesAsync(emailInexistente, "cualquier");

        // Assert
        Assert.Null(encontrado);
    }

    // ─── CambiarRol ─────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("Superadmin")]
    [InlineData("Administrador")]
    [InlineData("")]
    public async Task CambiarRol_RolInvalido_RetornaFalse(string rolInvalido)
    {
        // Arrange
        int usuarioId = 1;

        // Act
        var resultado = await _service.CambiarRolAsync(usuarioId, rolInvalido);

        // Assert
        Assert.False(resultado);
    }

    [Fact(Skip = "ExecuteUpdateAsync no es compatible con InMemory provider")]
    public async Task CambiarRol_RolValido_RetornaTrue()
    {
        // Arrange
        await _factory.SeedBaseAsync();

        // Act
        var resultado = await _service.CambiarRolAsync(1, "Gerente");

        // Assert
        Assert.True(resultado);
    }

    // ─── Eliminar ───────────────────────────────────────────────────────────────

    [Fact(Skip = "ExecuteDeleteAsync no es compatible con InMemory provider")]
    public async Task Eliminar_UsuarioExistente_EliminaCorrectamente()
    {
        // Arrange
        await _factory.SeedBaseAsync();

        // Act
        var result = await _service.Eliminar(1);

        // Assert
        Assert.True(result.IsSuccess);
    }

    // ─── Guardar (Insertar + Modificar) ─────────────────────────────────────────

    [Fact]
    public async Task Guardar_NuevoUsuario_InsertaCorrectamente()
    {
        // Arrange
        var usuario = new Usuarios
        {
            UsuarioId = 0,
            Nombre = "Pedro",
            Apellido = "Sanchez",
            Email = "pedro@test.com",
            Password = "clave",
            Rol = "Empleado"
        };

        // Act
        var result = await _service.Guardar(usuario);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Guardar_UsuarioExistente_ModificaCorrectamente()
    {
        // Arrange
        await _factory.SeedBaseAsync();
        var usuario = new Usuarios
        {
            UsuarioId = 1,
            Nombre = "AdminModificado",
            Apellido = "Test",
            Email = "admin@test.com",
            Password = "nuevaClave",
            Rol = "Gerente"
        };

        // Act
        var result = await _service.Guardar(usuario);

        // Assert
        Assert.True(result.IsSuccess);
        await using var ctx = _factory.CreateDbContext();
        var modificado = await ctx.Usuario.FindAsync(1);
        Assert.Equal("AdminModificado", modificado!.Nombre);
    }
}
