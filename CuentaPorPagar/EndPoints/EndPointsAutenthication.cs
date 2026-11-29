using System.Security.Claims;
using CuentasPorPagar.Data;
using CuentasPorPagar.Data.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CuentasPorPagar.Endpoints;

public static class EndpointsAutenticacion
{
    public static readonly string SessionInstanceId = Guid.NewGuid().ToString("N");

    public static void MapEndpointsAutenthication(this WebApplication app)
    {
        // Iniciar sesión (sirve para Empleado y Gerente según su rol en BD)
        app.MapPost("/auth/login", async (
            [FromForm] string email,
            [FromForm] string password,
            [FromForm] string? tipoAcceso,
            [FromForm] string? returnUrl,
            HttpContext httpContext,
            IDbContextFactory<ContextBD> contextFactory) =>
        {
            await using var contexto = await contextFactory.CreateDbContextAsync();
            var correoBuscado = email.Trim().ToLowerInvariant();
            var usuario = await contexto.Usuario
                .FirstOrDefaultAsync(u => u.Email.ToLower() == correoBuscado);

            if (usuario is null)
            {
                return LoginFailed(tipoAcceso, "Correo o contraseña incorrectos.");
            }

            // Comparamos la contraseña ingresada contra el hash guardado en BD
            var hasheador = new PasswordHasher<Usuarios>();
            var verificacion = hasheador.VerifyHashedPassword(usuario, usuario.Password, password);

            if (verificacion == PasswordVerificationResult.Failed)
            {
                return LoginFailed(tipoAcceso, "Correo o contraseña incorrectos.");
            }

            // Si seleccionó el acceso de Gerente, comprobamos que su rol en BD sea "Gerente"
            if (string.Equals(tipoAcceso, "gerente", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(usuario.Rol, "Gerente", StringComparison.OrdinalIgnoreCase))
            {
                return LoginFailed("gerente", "Esta cuenta no tiene permisos de Gerente.");
            }

            // Creamos los claims del usuario autenticado
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, usuario.UsuarioId.ToString()),
                new(ClaimTypes.Name, $"{usuario.Nombre} {usuario.Apellido}".Trim()),
                new(ClaimTypes.Email, usuario.Email),
                new(ClaimTypes.Role, usuario.Rol),
                new("SessionInstance", SessionInstanceId)
            };

            var identidad = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identidad);

            // Emitimos la cookie de autenticación (no persistente entre reinicios del navegador)
            await httpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties { IsPersistent = false });

            if (!string.IsNullOrWhiteSpace(returnUrl) && Uri.IsWellFormedUriString(returnUrl, UriKind.Relative))
            {
                var ruta = returnUrl.StartsWith('/') ? returnUrl : "/" + returnUrl.TrimStart('/');
                if (!ruta.Equals("/", StringComparison.OrdinalIgnoreCase)
                    && !ruta.StartsWith("/login", StringComparison.OrdinalIgnoreCase))
                {
                    return Results.Redirect(ruta);
                }
            }

            // Enviamos a la pantalla correspondiente según el rol
            var destino = string.Equals(usuario.Rol, "Gerente", StringComparison.OrdinalIgnoreCase)
                ? "/Reportes/General"
                : "/Reporte/empleado";

            return Results.Redirect(destino);
        });

        // Cerrar sesión
        app.MapPost("/auth/logout", async (HttpContext httpContext) =>
        {
            await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return Results.Redirect("/login");
        });
    }

    private static IResult LoginFailed(string? tipoAcceso, string mensaje)
    {
        var tipo = string.IsNullOrWhiteSpace(tipoAcceso) ? "empleado" : tipoAcceso;
        return Results.Redirect($"/login?tipo={Uri.EscapeDataString(tipo)}&error={Uri.EscapeDataString(mensaje)}");
    }
}