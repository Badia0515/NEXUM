using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Aplicada1.Core;
using CuentasPorPagar.Data;
using CuentasPorPagar.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CuentasPorPagar.Services
{
    public class IncidenciaService(IDbContextFactory<ContextBD> contextFactory) : IServiceResult<Incidencia, int>
    {
        public async Task<Result<Incidencia?>> Buscar(int id)
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            return await context.Incidencias
                .Include(i => i.Usuario)
                .Include(i => i.EmpleadoAsignado)
                .Include(i => i.Factura)
                .FirstOrDefaultAsync(i => i.IncidenciaId == id);
        }

        public async Task<bool> Existe(int id)
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            return await context.Incidencias.AnyAsync(i => i.IncidenciaId == id);
        }

        public async Task<Result> Eliminar(int id)
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            var incidencia = await context.Incidencias.FirstOrDefaultAsync(i => i.IncidenciaId == id);
            if (incidencia == null)
            {
                return Result.Failure(new Error("Incidencia.NoEncontrada", "La incidencia no fue encontrada."));
            }

            context.Incidencias.Remove(incidencia);
            var eliminado = await context.SaveChangesAsync() > 0;
            return Result.Success(eliminado);
        }

        public async Task<Result<List<Incidencia>>> GetList(Expression<Func<Incidencia, bool>> criterio)
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            var lista = await context.Incidencias
                .Include(i => i.Usuario)
                .Include(i => i.EmpleadoAsignado)
                .Include(i => i.Factura)
                .Where(criterio)
                .AsNoTracking()
                .OrderByDescending(i => i.FechaRegistro)
                .ThenByDescending(i => i.IncidenciaId)
                .ToListAsync();

            return Result.Success(lista);
        }

        public async Task<bool> Insertar(Incidencia incidencia)
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            incidencia.Usuario = null;
            incidencia.EmpleadoAsignado = null;
            incidencia.Factura = null;
            if (string.IsNullOrWhiteSpace(incidencia.EstadoRevision))
            {
                incidencia.EstadoRevision = "Pendiente";
            }
            context.Incidencias.Add(incidencia);
            return await context.SaveChangesAsync() > 0;
        }

        public async Task<bool> Editar(Incidencia incidencia)
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            incidencia.Usuario = null;
            incidencia.EmpleadoAsignado = null;
            incidencia.Factura = null;
            context.Incidencias.Update(incidencia);
            return await context.SaveChangesAsync() > 0;
        }

        public async Task<Result> Guardar(Incidencia incidencia)
        {
            bool guardado;
            if (!await Existe(incidencia.IncidenciaId))
            {
                guardado = await Insertar(incidencia);
            }
            else
            {
                guardado = await Editar(incidencia);
            }

            return guardado
                ? Result.Success(true)
                : Result.Failure(new Error("Incidencia.ErrorGuardar", "No se pudo guardar la incidencia."));
        }

        public async Task<Result> ResponderEmpleado(int incidenciaId, string respuesta)
        {
            if (string.IsNullOrWhiteSpace(respuesta))
            {
                return Result.Failure(new Error("Incidencia.RespuestaVacia", "Debe ingresar una respuesta para el gerente."));
            }

            await using var context = await contextFactory.CreateDbContextAsync();
            var incidencia = await context.Incidencias.FirstOrDefaultAsync(i => i.IncidenciaId == incidenciaId);
            if (incidencia == null)
            {
                return Result.Failure(new Error("Incidencia.NoEncontrada", "La incidencia no fue encontrada."));
            }

            incidencia.RespuestaEmpleado = respuesta.Trim();
            incidencia.FechaRespuesta = DateOnly.FromDateTime(DateTime.Today);
            incidencia.EstadoRevision = "Corregida";

            var guardado = await context.SaveChangesAsync() > 0;
            return guardado
                ? Result.Success(true)
                : Result.Failure(new Error("Incidencia.ErrorRespuesta", "No se pudo registrar la respuesta."));
        }

        public async Task<Result> CambiarEstadoRevision(int incidenciaId, string nuevoEstado)
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            var incidencia = await context.Incidencias.FirstOrDefaultAsync(i => i.IncidenciaId == incidenciaId);
            if (incidencia == null)
            {
                return Result.Failure(new Error("Incidencia.NoEncontrada", "La incidencia no fue encontrada."));
            }

            incidencia.EstadoRevision = nuevoEstado;
            var guardado = await context.SaveChangesAsync() > 0;
            return guardado
                ? Result.Success(true)
                : Result.Failure(new Error("Incidencia.ErrorEstado", "No se pudo actualizar el estado de revision."));
        }
    }
}
