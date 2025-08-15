using GreenWall.Api.Data;
using GreenWall.Api.DTOs;
using GreenWall.Api.Entidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GreenWall.Api.Servicios
{
    // La clase ahora implementa correctamente la interfaz actualizada.
    public class CotizacionService : ICotizacionService
    {
        private readonly ApplicationDbContext _context;
        private const decimal MARGEN_GANANCIA = 1.30m;

        public CotizacionService(ApplicationDbContext context) { _context = context; }

        // Método que solo calcula y devuelve el resultado, SIN GUARDAR
        public async Task<ResultadoCotizacionDto> PrevisualizarCotizacion(CotizacionPeticionDto peticion)
        {
            var resultado = await RealizarCalculo(peticion);
            resultado.Detalles = "Este es un costo estimado. Confirma para enviar tu solicitud a un asesor.";
            return resultado;
        }

        // Método que calcula Y GUARDA la cotización
        public async Task ConfirmarCotizacion(CotizacionPeticionDto peticion, string usuarioId)
        {
            var resultado = await RealizarCalculo(peticion);

            var nuevaCotizacion = new Cotizacion
            {
                UsuarioId = usuarioId,
                ProductoId = peticion.ProductoId,
                MetrosCuadrados = peticion.MetrosCuadrados,
                CostoTotal = resultado.CostoTotal,
                FechaCreacion = DateTime.Now,
                Estatus = "Nueva"
            };

            _context.Cotizaciones.Add(nuevaCotizacion);
            await _context.SaveChangesAsync();
        }

        // --- MÉTODO PRIVADO REUTILIZABLE PARA EL CÁLCULO ---
        private async Task<ResultadoCotizacionDto> RealizarCalculo(CotizacionPeticionDto peticion)
        {
            var producto = await _context.Productos
                .Include(p => p.ProductoMateriales)
                .ThenInclude(pm => pm.Material)
                .FirstOrDefaultAsync(p => p.Id == peticion.ProductoId);

            if (producto == null) throw new Exception("Producto no encontrado");

            decimal costoTotalMaterialesPorM2 = 0;
            foreach (var item in producto.ProductoMateriales)
            {
                var ultimoMovimiento = await _context.MovimientosInventario
                    .Where(m => m.MaterialId == item.Material.Id)
                    .OrderByDescending(m => m.Fecha)
                    .FirstOrDefaultAsync();

                decimal costoPromedioActual = ultimoMovimiento?.CostoPromedioPonderado ?? 0;
                costoTotalMaterialesPorM2 += item.CantidadPorM2 * costoPromedioActual;
            }

            decimal costoTotalProyecto = costoTotalMaterialesPorM2 * peticion.MetrosCuadrados;
            decimal precioFinalCliente = costoTotalProyecto * MARGEN_GANANCIA;

            return new ResultadoCotizacionDto
            {
                NombreProducto = producto.Nombre,
                MetrosCuadrados = peticion.MetrosCuadrados,
                CostoTotal = precioFinalCliente
                // El campo "Detalles" se añade en el método público.
            };
        }
    }
}