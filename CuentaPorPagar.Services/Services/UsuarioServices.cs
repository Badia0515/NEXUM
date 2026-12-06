using CuentasPorPagar.Data;
using Microsoft.EntityFrameworkCore;
using Aplicada1.Core;
using Microsoft.AspNetCore.Identity;
using System.Linq.Expressions;
using CuentasPorPagar.Data.Models;

namespace CuentasPorPagar.Services;

public class UsuarioServices(IDbContextFactory<ContextBD> contextFactory) : IServiceResult<Usuarios, int>
{
    private readonly PasswordHasher<Usuarios> _hasher = new();

    public async Task<Result<Usuarios?>> Buscar (int UsuarioId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Usuario.FirstOrDefaultAsync(u => u.UsuarioId == UsuarioId);
    }

    public async Task<bool> Existe(int UsuarioId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Usuario.AnyAsync(u => u.UsuarioId == UsuarioId);
    }

    public async Task<Result> Guardar(Usuarios usuario)
    {
        if(!await Existe(usuario.UsuarioId))
        {
            var inserto = await Insertar(usuario);
            return Result.Success(inserto);
        }
        else
        {
            var modificando = await Modificar(usuario);
            return modificando
                ? Result.Success(true)
                : Result.Failure(new Error("Usuario.ErrorModificar", "No se pudo actualizar el usuario."));
        }
    }

    public async Task<bool> Modificar (Usuarios usuario)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();

        var existente = await contexto.Usuario.FirstOrDefaultAsync(u => u.UsuarioId == usuario.UsuarioId);
        if (existente == null)
            return false;

        var correo = usuario.Email.Trim().ToLower();
        bool existeCorreo = await contexto.Usuario
            .AnyAsync(u => u.Email.ToLower() == correo && u.UsuarioId != usuario.UsuarioId);

        if (existeCorreo)
            return false;

        existente.Nombre = usuario.Nombre.Trim();
        existente.Apellido = usuario.Apellido.Trim();
        existente.Email = usuario.Email.Trim();
        existente.Rol = usuario.Rol;

        if (!string.IsNullOrWhiteSpace(usuario.Password) && usuario.Password != existente.Password)
        {
            existente.Password = _hasher.HashPassword(existente, usuario.Password);
        }

        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<bool> Insertar (Usuarios usuario)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();

        var correo = usuario.Email.Trim().ToLower();
        bool existeCorreo = await contexto.Usuario
            .AnyAsync(u => u.Email.ToLower() == correo);

        if (existeCorreo)
            return false;

        usuario.Email = usuario.Email.Trim();
        usuario.Password = _hasher.HashPassword(usuario, usuario.Password);

        contexto.Usuario.Add(usuario);

        return await contexto.SaveChangesAsync() > 0;
    }

    public async Task<Result> Eliminar(int UsuarioId)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();

        var eliminado = await contexto.Usuario
            .Where(u => u.UsuarioId == UsuarioId)
            .ExecuteDeleteAsync() > 0;

        return Result.Success(eliminado);
    }

    public async Task<Result<List<Usuarios>>> GetList(Expression<Func<Usuarios, bool>> criterio)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();
        return await contexto.Usuario.Where(criterio).AsNoTracking().ToListAsync();
    }

    public async Task<Usuarios?> ValidarCredencialesAsync(string Email, string Password)
    {
        await using var contexto = await contextFactory.CreateDbContextAsync();

        var correo = Email.Trim().ToLower();
        var usuario = await contexto.Usuario.FirstOrDefaultAsync(u => u.Email.ToLower() == correo);

        if (usuario == null)
            return null;

        var resultado = _hasher.VerifyHashedPassword(usuario, usuario.Password, Password);
        if(resultado == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return usuario;
    }

    public async Task<bool> CambiarRolAsync(int usuarioId, string nuevoRol)
    {
        if (nuevoRol != "Empleado" && nuevoRol != "Gerente")
            return false;

        await using var contexto = await contextFactory.CreateDbContextAsync();
        var filas = await contexto.Usuario
            .Where(u => u.UsuarioId == usuarioId)
            .ExecuteUpdateAsync(s => s.SetProperty(u => u.Rol, nuevoRol));

        return filas > 0;
    }
}
