using ApexCharts;
using CuentasPorPagar.Components;
using CuentasPorPagar.Data;
using CuentasPorPagar.Services;
using Microsoft.EntityFrameworkCore;
using CuentasPorPagar.Endpoints;
using Microsoft.AspNetCore.Authentication.Cookies;
using CuentaPorPagar.Services.Services;
using CuentaPorPagar.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var Conexion = builder.Configuration.GetConnectionString("Conexion");
builder.Services.AddDbContextFactory<ContextBD>(options => options.UseSqlServer(Conexion));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "CuentasPorPagar.Auth";
        options.LoginPath = "/login";
        options.AccessDeniedPath = "acceso-denegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddScoped<DevolucionesService>();
builder.Services.AddScoped<FacturaServices>();
builder.Services.AddScoped<PagosService>();
builder.Services.AddScoped<ProveedoresService>();
builder.Services.AddScoped<TransaccionServices>();
builder.Services.AddApexCharts();
builder.Services.AddScoped<UsuarioServices>();
var app = builder.Build();

await iniciarUsuarios.CrearAdministradorAsync(app.Services);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
