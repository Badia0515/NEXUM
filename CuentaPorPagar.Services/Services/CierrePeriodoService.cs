using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Aplicada1.Core;
using CuentasPorPagar.Data;
using CuentasPorPagar.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CuentasPorPagar.Services
{
    public class CierrePeriodoService(IDbContextFactory<ContextBD> contextFactory) : IServiceResult<CierrePeriodo, int>
    {
        public async Task<Result<CierrePeriodo?>> Buscar(int id)
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            return await context.CierresPeriodo
                .Include(c => c.Usuario)
                .FirstOrDefaultAsync(c => c.CierrePeriodoId == id);
        }

        public async Task<bool> Existe(int id)
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            return await context.CierresPeriodo.AnyAsync(c => c.CierrePeriodoId == id);
        }

        public async Task<Result> Eliminar(int id)
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            var cierre = await context.CierresPeriodo.FirstOrDefaultAsync(c => c.CierrePeriodoId == id);
            if (cierre == null)
            {
                return Result.Failure(new Error("CierrePeriodo.NoEncontrado", "El cierre de período no fue encontrado."));
            }

            context.CierresPeriodo.Remove(cierre);
            var eliminado = await context.SaveChangesAsync() > 0;
            return Result.Success(eliminado);
        }

        public async Task<Result<List<CierrePeriodo>>> GetList(Expression<Func<CierrePeriodo, bool>> criterio)
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            var lista = await context.CierresPeriodo
                .Include(c => c.Usuario)
                .Where(criterio)
                .AsNoTracking()
                .OrderByDescending(c => c.FechaCierre)
                .ThenByDescending(c => c.CierrePeriodoId)
                .ToListAsync();

            return Result.Success(lista);
        }

        public async Task<bool> Insertar(CierrePeriodo cierre)
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            cierre.Usuario = null;
            cierre.NumeroCierre = await GenerarSiguienteNumeroCierre();
            context.CierresPeriodo.Add(cierre);
            return await context.SaveChangesAsync() > 0;
        }

        public async Task<bool> Editar(CierrePeriodo cierre)
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            cierre.Usuario = null;
            context.CierresPeriodo.Update(cierre);
            return await context.SaveChangesAsync() > 0;
        }

        public async Task<Result> Guardar(CierrePeriodo cierre)
        {
            bool guardado;
            if (!await Existe(cierre.CierrePeriodoId))
            {
                guardado = await Insertar(cierre);
            }
            else
            {
                guardado = await Editar(cierre);
            }

            return guardado
                ? Result.Success(true)
                : Result.Failure(new Error("CierrePeriodo.ErrorGuardar", "No se pudo guardar el cierre de período."));
        }

        public async Task<bool> ExisteNumeroCierre(string numeroCierre, int excluirId = 0)
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            var normalizado = numeroCierre.Trim().ToLower();
            return await context.CierresPeriodo
                .AnyAsync(c => c.NumeroCierre.ToLower() == normalizado && c.CierrePeriodoId != excluirId);
        }

        public async Task<string> GenerarSiguienteNumeroCierre()
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            var ultimoId = await context.CierresPeriodo
                .OrderByDescending(c => c.CierrePeriodoId)
                .Select(c => c.CierrePeriodoId)
                .FirstOrDefaultAsync();

            return $"CP-{(ultimoId + 1):D4}";
        }

        public async Task<int> ContarFacturasPorPeriodo(int mes, int anio)
        {
            await using var context = await contextFactory.CreateDbContextAsync();
            return await context.Facturas
                .CountAsync(f => f.Fecha.Month == mes && f.Fecha.Year == anio);
        }
    }
}
