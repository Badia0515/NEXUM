using ApexCharts;
using BootstrapBlazor;
using CuentaPorPagar.Data;
using CuentasPorPagar.Components;
using CuentasPorPagar.Data;
using CuentasPorPagar.Endpoints;
using CuentasPorPagar.Hubs;
using CuentasPorPagar.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Blazor y BlazorBootstrap
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddBootstrapBlazor();

// Base de datos con IDbContextFactory para tus servicios
var connectionString = builder.Configuration.GetConnectionString("Conexion")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'Conexion'.");

builder.Services.AddDbContextFactory<ContextBD>(options =>
    options.UseSqlServer(connectionString));

// Autenticación por cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "CuentasPorPagar.Auth";
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/acceso-denegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.Events = new CookieAuthenticationEvents
        {
            OnValidatePrincipal = async context =>
            {
                var instanceClaim = context.Principal?.FindFirst("SessionInstance")?.Value;
                if (instanceClaim != EndpointsAutenticacion.SessionInstanceId)
                {
                    context.RejectPrincipal();
                    await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                }
            }
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

// Servicios
builder.Services.AddScoped<DevolucionesService>();
builder.Services.AddScoped<FacturaServices>();
builder.Services.AddScoped<PagosService>();
builder.Services.AddScoped<ProveedoresService>();
builder.Services.AddScoped<TransaccionServices>();
builder.Services.AddScoped<UsuarioServices>();
builder.Services.AddScoped<CierrePeriodoService>();
builder.Services.AddScoped<IncidenciaService>();
builder.Services.AddApexCharts();
builder.Services.AddSignalR();

var app = builder.Build();

app.Use((context, next) =>
{
    _ = context.Connection.LocalIpAddress;
    _ = context.Connection.RemoteIpAddress;

    return next(context);
});

// Crea el usuario Gerente inicial si aún no existe en la BD
await iniciarUsuarios.CrearAdministradorAsync(app.Services);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAntiforgery();

// Primero autenticación y luego autorización
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapEndpointsAutenthication();
app.MapHub<NotificacionHub>("/notificacionHub");

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();