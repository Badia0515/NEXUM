using CuentasPorPagar.Data.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace CuentasPorPagar.Hubs;

[Authorize]
public sealed class NotificacionHub : Hub
{
    private static readonly List<PagoNotificacion> _pendientes = new();
    private static readonly Lock _lock = new();

    public static void GuardarPendiente(PagoNotificacion notificacion)
    {
        lock (_lock)
        {
            _pendientes.Add(notificacion);
            if (_pendientes.Count > 50)
            {
                _pendientes.RemoveAt(0);
            }
        }
    }

    public override async Task OnConnectedAsync()
    {
        string? rol = null;
        if (Context.User?.IsInRole("Gerente") == true)
        {
            rol = "Gerente";
        }
        else if (Context.User?.IsInRole("Empleado") == true)
        {
            rol = "Empleado";
        }

        if (rol != null)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, rol);

            List<PagoNotificacion> delRol;
            lock (_lock)
            {
                delRol = _pendientes.Where(n => n.DestinatarioRol == rol).ToList();
            }

            foreach (var item in delRol)
            {
                await Clients.Caller.SendAsync("RecibirNotificacion", item);
            }
        }

        await base.OnConnectedAsync();
    }

    public Task EliminarNotificacion(int pagoId, string estadoPago)
    {
        string? rol = Context.User?.IsInRole("Gerente") == true
            ? "Gerente"
            : (Context.User?.IsInRole("Empleado") == true ? "Empleado" : null);

        if (rol != null)
        {
            lock (_lock)
            {
                _pendientes.RemoveAll(n => n.DestinatarioRol == rol && n.PagoId == pagoId && n.EstadoPago == estadoPago);
            }
        }

        return Task.CompletedTask;
    }
}
