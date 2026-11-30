using CuentasPorPagar.Data.Models;
using CuentasPorPagar.Services;
using Microsoft.AspNetCore.Identity;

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
        var usuario = new Usuarios
        {
            UsuarioId = 0,
            Nombre = "Juan",
            Apellido = "Perez",
            Email = "juan@test.com",
            Password = "clave123",
            Rol = "Empleado"
        };

        var resultado = await _service.Insertar(usuario);

        Assert.True(resultado);
    }

    [Fact]
    public async Task Insertar_EmailDuplicado_RetornaFalse()
    {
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
        var resultado = await _service.Insertar(usuario2);

        Assert.False(resultado);
    }

    [Fact]
    public async Task Insertar_HashearPassword_NoGuardaTextoPlano()
    {
        var usuario = new Usuarios
        {
            UsuarioId = 0,
            Nombre = "Ana",
            Apellido = "Gomez",
            Email = "ana@test.com",
            Password = "claveSecreta",
            Rol = "Empleado"
        };

        await _service.Insertar(usuario);

        var ctx = _factory.CreateDbContext();
        var guardado = await ctx.Usuario.FindAsync(usuario.UsuarioId);
        Assert.NotNull(guardado);
        Assert.NotEqual("claveSecreta", guardado.Password);
    }

    // ─── Existe ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Existe_UsuarioExistente_RetornaTrue()
    {
        await _factory.SeedBaseAsync();
        var existe = await _service.Existe(1);
        Assert.True(existe);
    }

    [Fact]
    public async Task Existe_UsuarioInexistente_RetornaFalse()
    {
        var existe = await _service.Existe(9999);
        Assert.False(existe);
    }

    // ─── Buscar ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Buscar_UsuarioExistente_RetornaUsuario()
    {
        await _factory.SeedBaseAsync();
        var result = await _service.Buscar(1);

        Assert.NotNull(result.Value);
        Assert.Equal(1, result.Value!.UsuarioId);
    }

    [Fact]
    public async Task Buscar_UsuarioInexistente_RetornaNull()
    {
        var result = await _service.Buscar(9999);
        Assert.Null(result.Value);
    }

    // ─── GetList ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetList_TodosLosUsuarios_RetornaLista()
    {
        await _factory.SeedBaseAsync();
        var result = await _service.GetList(u => true);

        Assert.True(result.IsSuccess);
        Assert.NotEmpty(result.Value!);
    }

    [Fact]
    public async Task GetList_FiltradoPorRol_RetornaCorrectamente()
    {
        await _factory.SeedBaseAsync();
        var result = await _service.GetList(u => u.Rol == "Empleado");

        Assert.True(result.IsSuccess);
        Assert.All(result.Value!, u => Assert.Equal("Empleado", u.Rol));
    }

    // ─── ValidarCredenciales ────────────────────────────────────────────────────

    [Fact]
    public async Task ValidarCredenciales_CorrectaContraseña_RetornaUsuario()
    {
        // Insertar con password plano (Insertar lo hashea internamente)
        var usuario = new Usuarios
        {
            Nombre = "Carlos",
            Apellido = "Ruiz",
            Email = "carlos@test.com",
            Password = "mi_clave_segura",
            Rol = "Gerente"
        };
        await _service.Insertar(usuario);

        var encontrado = await _service.ValidarCredencialesAsync("carlos@test.com", "mi_clave_segura");

        Assert.NotNull(encontrado);
        Assert.Equal("carlos@test.com", encontrado!.Email.ToLower());
    }

    [Fact]
    public async Task ValidarCredenciales_ContraseñaIncorrecta_RetornaNull()
    {
        var usuario = new Usuarios
        {
            Nombre = "Luis",
            Apellido = "Torres",
            Email = "luis@test.com",
            Password = "clave_correcta",
            Rol = "Empleado"
        };
        await _service.Insertar(usuario);

        var encontrado = await _service.ValidarCredencialesAsync("luis@test.com", "clave_incorrecta");

        Assert.Null(encontrado);
    }

    [Fact]
    public async Task ValidarCredenciales_EmailInexistente_RetornaNull()
    {
        var encontrado = await _service.ValidarCredencialesAsync("noexiste@test.com", "cualquier");
        Assert.Null(encontrado);
    }

    // ─── CambiarRol ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task CambiarRol_RolInvalido_RetornaFalse()
    {
        // Este test no necesita DB porque la validación del rol es lo primero
        var resultado = await _service.CambiarRolAsync(1, "Superadmin");
        Assert.False(resultado);
    }

    [Fact(Skip = "ExecuteUpdateAsync no es compatible con InMemory provider")]
    public async Task CambiarRol_RolValido_RetornaTrue()
    {
        await _factory.SeedBaseAsync();
        var resultado = await _service.CambiarRolAsync(1, "Gerente");
        Assert.True(resultado);
    }

    // ─── Eliminar ───────────────────────────────────────────────────────────────

    [Fact(Skip = "ExecuteDeleteAsync no es compatible con InMemory provider")]
    public async Task Eliminar_UsuarioExistente_EliminaCorrectamente()
    {
        await _factory.SeedBaseAsync();
        var result = await _service.Eliminar(1);
        Assert.True(result.IsSuccess);
    }

    // ─── Guardar (Insertar + Modificar) ─────────────────────────────────────────

    [Fact]
    public async Task Guardar_NuevoUsuario_InsertaCorrectamente()
    {
        var usuario = new Usuarios
        {
            UsuarioId = 0,
            Nombre = "Pedro",
            Apellido = "Sanchez",
            Email = "pedro@test.com",
            Password = "clave",
            Rol = "Empleado"
        };

        var result = await _service.Guardar(usuario);
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Guardar_UsuarioExistente_ModificaCorrectamente()
    {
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

        var result = await _service.Guardar(usuario);
        Assert.True(result.IsSuccess);

        var ctx = _factory.CreateDbContext();
        var modificado = await ctx.Usuario.FindAsync(1);
        Assert.Equal("AdminModificado", modificado!.Nombre);
    }
}
