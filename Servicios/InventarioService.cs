using GreenWall.Api.Data;
using GreenWall.Api.Entidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

public interface IInventarioService
{
    Task RegistrarEntrada(int materialId, int cantidad, decimal costoUnitario);
    Task RegistrarSalidaPorCotizacion(Cotizacion cotizacion);
}

public class InventarioService : IInventarioService
{
    private readonly ApplicationDbContext _context;
    public InventarioService(ApplicationDbContext context) { _context = context; }

    public async Task RegistrarEntrada(int materialId, int cantidad, decimal costoUnitario)
    {
        var ultimoMovimiento = await _context.MovimientosInventario
            .Where(m => m.MaterialId == materialId)
            .OrderByDescending(m => m.Fecha)
            .FirstOrDefaultAsync();

        int saldoCantidadAnterior = ultimoMovimiento?.SaldoCantidad ?? 0;
        decimal saldoValorAnterior = ultimoMovimiento?.SaldoValor ?? 0;

        var nuevoMovimiento = new MovimientoInventario
        {
            MaterialId = materialId,
            Fecha = DateTime.Now,
            Tipo = "Entrada",
            CantidadEntrada = cantidad,
            CostoUnitarioEntrada = costoUnitario,
            Debe = cantidad * costoUnitario,
            SaldoCantidad = saldoCantidadAnterior + cantidad,
            SaldoValor = saldoValorAnterior + (cantidad * costoUnitario)
        };
        nuevoMovimiento.CostoPromedioPonderado = nuevoMovimiento.SaldoValor / nuevoMovimiento.SaldoCantidad;
        _context.MovimientosInventario.Add(nuevoMovimiento);
        await _context.SaveChangesAsync();
    }

    public async Task RegistrarSalidaPorCotizacion(Cotizacion cotizacion)
    {
        var receta = await _context.ProductoMateriales
            .Where(pm => pm.ProductoId == cotizacion.ProductoId)
            .ToListAsync();

        foreach (var ingrediente in receta)
        {
            int cantidadRequerida = (int)(ingrediente.CantidadPorM2 * cotizacion.MetrosCuadrados);
            var ultimoMovimiento = await _context.MovimientosInventario
                .Where(m => m.MaterialId == ingrediente.MaterialId)
                .OrderByDescending(m => m.Fecha).FirstOrDefaultAsync();

            if (ultimoMovimiento == null || ultimoMovimiento.SaldoCantidad < cantidadRequerida)
            {
                var material = await _context.Materiales.FindAsync(ingrediente.MaterialId);
                throw new Exception($"Stock insuficiente para '{material?.Nombre}'. Se requieren {cantidadRequerida}, disponibles {ultimoMovimiento?.SaldoCantidad ?? 0}.");
            }

            decimal costoSalida = cantidadRequerida * ultimoMovimiento.CostoPromedioPonderado;
            var nuevoMovimiento = new MovimientoInventario
            {
                MaterialId = ingrediente.MaterialId,
                Fecha = DateTime.Now,
                Tipo = "Salida",
                CantidadSalida = cantidadRequerida,
                Haber = costoSalida,
                SaldoCantidad = ultimoMovimiento.SaldoCantidad - cantidadRequerida,
                SaldoValor = ultimoMovimiento.SaldoValor - costoSalida,
                CostoPromedioPonderado = ultimoMovimiento.CostoPromedioPonderado
            };
            _context.MovimientosInventario.Add(nuevoMovimiento);
        }
        await _context.SaveChangesAsync();
    }
}