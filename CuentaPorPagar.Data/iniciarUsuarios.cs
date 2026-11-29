using CuentasPorPagar.Data;
using CuentasPorPagar.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CuentaPorPagar.Data;

public class iniciarUsuarios
{
    public static async Task CrearAdministradorAsync(IServiceProvider servicios)
    {
        using var scope = servicios.CreateScope();
        var contextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<ContextBD>>();
        await using var contexto = await contextFactory.CreateDbContextAsync();
        var hasheador = new PasswordHasher<Usuarios>();

        const string correoGerente = "juanPerez@cuentasporpagar.local.ad";
        const string claveInicial = "Aplicada1";

        bool existe = await contexto.Usuario.AnyAsync(u => u.Email.ToLower() == correoGerente.ToLower());
        if (existe)
            return;

        var gerente = new Usuarios
        {
            Nombre = "administrador",
            Apellido = "Principal",
            Email = correoGerente,
            Rol = "Gerente"
        };

        gerente.Password = hasheador.HashPassword(gerente, claveInicial);

        contexto.Usuario.Add(gerente);
        await contexto.SaveChangesAsync();
    }
}

