using ApexCharts;
using BootstrapBlazor;
using CuentaPorPagar.Data;
using CuentasPorPagar.Components;
using CuentasPorPagar.Data;
using CuentasPorPagar.Endpoints;
using CuentasPorPagar.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Blazor y BlazorBootstrap
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddBootstrapBlazor();

// Base de datos con tu ContextBD
builder.Services.AddDbContext<ContextBD>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Autenticación por cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "CuentasPorPagar.Auth";
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/acceso-denegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

// Servicio propio de usuarios
builder.Services.AddScoped<DevolucionesService>();
builder.Services.AddScoped<FacturaServices>();
builder.Services.AddScoped<PagosService>();
builder.Services.AddScoped<ProveedoresService>();
builder.Services.AddScoped<TransaccionServices>();
builder.Services.AddApexCharts();
builder.Services.AddScoped<UsuarioServices>();
var app = builder.Build();

// Crea el usuario Gerente inicial si aún no existe en la BD
await iniciarUsuarios.CrearAdministradorAsync(app.Services);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// Primero autenticación y luego autorización
app.UseAuthentication();
app.UseAuthorization();

app.MapEndpointsAutenthication();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();