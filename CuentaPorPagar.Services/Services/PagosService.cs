using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Aplicada1.Core;
using CuentasPorPagar.Data;
using CuentasPorPagar.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CuentasPorPagar.Services
{
    public class PagosService(IDbContextFactory<ContextBD> contextFactory):IServiceResult<Pagos, int>
    {
        public async Task<Result<Pagos?>> Buscar(int id)
        {
            await using var context = await contextFactory.CreateDbContextAsync();

            return await context.pagos.FirstOrDefaultAsync(P => P.PagosId == id);
        }

        public async Task<bool> Existe(int id)
        {
            await using var context = await contextFactory.CreateDbContextAsync();

            return await context.pagos.AnyAsync(P => P.PagosId == id);
        }

        public async Task<Result> Eliminar(int id)
        {
            await using var context = await contextFactory.CreateDbContextAsync();

            var Eliminado = await context.pagos.Where(P => P.PagosId == id).ExecuteDeleteAsync() > 0;

            return Result.Success(Eliminado);
        }

        public async Task<Result<List<Pagos>>> GetList(Expression<Func<Pagos, bool>> criterio)
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            var lista = await context.pagos.Include(p => p.Factura).ThenInclude(f => f!.Proveedor).AsNoTracking().Where(criterio).ToListAsync();
            return Result.Success(lista);
        }

        public async Task<bool> Insertar(Pagos pagos, int? usuarioId = null)
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            context.pagos.Add(pagos);
            var guardado = await context.SaveChangesAsync() > 0;

            if (guardado)
            {
                await AgregarTransaccion(
                    context,
                    pagos.PagosId,
                    ObtenerAccion(TipoAccion.PagoProgramado),
                    $"Pago programado por $ {pagos.Monto:N2} ({pagos.TipoPago} - Ref: {pagos.Referencia})",
                    usuarioId
                );
                await context.SaveChangesAsync();
            }

            return guardado;
        }

        public async Task<bool> Editar(Pagos pagos)
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            context.pagos.Update(pagos);
            return await context.SaveChangesAsync() > 0;
        }

        public async Task<Result> Guardar(Pagos pagos) => await Guardar(pagos, null);

        public async Task<Result> Guardar(Pagos pagos, int? usuarioId)
        {
            bool Guardando;
            if (!await Existe(pagos.PagosId))
            {
                Guardando = await Insertar(pagos, usuarioId);
            }
            else
            {
                Guardando = await Editar(pagos);
            }
            return Result.Success(Guardando);
        }
        public async Task<bool> CambiarEstado(int pagosId, string nuevoEstado, int? usuarioId = null)
        {
            await using var contexto = await contextFactory.CreateDbContextAsync();
            var pago = await contexto.pagos.FindAsync(pagosId);

            if (pago == null)
            {
                return false;
            }

            pago.Estado = nuevoEstado;

            if (nuevoEstado == "Aprobada")
            {
                var factura = await contexto.Facturas.FindAsync(pago.FacturaId);
                if (factura != null)
                {
                    factura.Estado = "Pagada";
                }

                await AgregarTransaccion(
                    contexto,
                    pago.PagosId,
                    ObtenerAccion(TipoAccion.PagoAprobado),
                    $"Pago aprobado por $ {pago.Monto:N2}",
                    usuarioId
                );
            }
            else if (nuevoEstado == "Rechazada")
            {
                await AgregarTransaccion(
                    contexto,
                    pago.PagosId,
                    ObtenerAccion(TipoAccion.PagoRechazado),
                    $"Pago rechazado por $ {pago.Monto:N2}",
                    usuarioId
                );
            }
            else if (nuevoEstado == "Emitido")
            {
                await AgregarTransaccion(
                    contexto,
                    pago.PagosId,
                    ObtenerAccion(TipoAccion.PagoEmitido),
                    $"Pago emitido por $ {pago.Monto:N2}",
                    usuarioId
                );
            }
            else if (nuevoEstado == "Por Aprobar")
            {
                var factura = await contexto.Facturas.FindAsync(pago.FacturaId);
                if (factura != null && factura.Estado == "Pagada")
                {
                    bool tieneOtrosAprobados = await contexto.pagos
                        .AnyAsync(p => p.FacturaId == pago.FacturaId && p.PagosId != pagosId && p.Estado == "Aprobada");

                    if (!tieneOtrosAprobados)
                    {
                        factura.Estado = "Pendiente";
                    }
                }

                await AgregarTransaccion(
                    contexto,
                    pago.PagosId,
                    "Pago Retornado",
                    $"Pago retornado a Por Aprobar por $ {pago.Monto:N2}",
                    usuarioId
                );
            }

            return await contexto.SaveChangesAsync() > 0;
        }
        private async Task AgregarTransaccion(ContextBD context, int pagoId, string accion, string detalle, int? usuarioId = null)
        {
            int usuarioFinalId = usuarioId ?? await context.Usuario
                .Where(u => u.Rol == "Empleado")
                .Select(u => u.UsuarioId)
                .FirstOrDefaultAsync();

            var transaccion = new Transacciones
            {
                PagoId = pagoId,
                UsuarioId = usuarioFinalId,
                Accion = accion,
                Fecha = DateOnly.FromDateTime(DateTime.Now),
                Detalle = detalle
            };

            context.transacciones.Add(transaccion);
        }
        private string ObtenerAccion(TipoAccion tipo)
        {
            if (tipo == TipoAccion.PagoProgramado)
            {
                return "Pago Programado";
            }
            else if (tipo == TipoAccion.PagoAprobado)
            {
                return "Pago Aprobado";
            }
            else if (tipo == TipoAccion.PagoRechazado)
            {
                return "Pago Rechazado";
            }
            else
            {
                return "Pago Emitido";
            }
        }
        public enum TipoAccion
        {
            PagoProgramado = 1,
            PagoAprobado = 2,
            PagoRechazado = 3,
            PagoEmitido = 4
        }
        // Reporte

        public async Task<Result<int>> GetCantidadPorEstado(string estado)
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            var cantidad = await context.pagos.CountAsync(p => p.Estado == estado);
            return Result.Success(cantidad);
        }
    }
}
