using GreenWall.Api.Data;
using GreenWall.Api.DTOs;
using GreenWall.Api.Entidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

[Authorize(Roles = "Administrador")]
[Route("api/[controller]")]
[ApiController]
public class MaterialesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public MaterialesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Materiales/con-stock -> Obtiene TODOS los materiales con su stock actual.
    /// <summary>
    /// Obtiene una lista de todos los materiales (activos e inactivos) y calcula su stock actual.
    /// Ideal para vistas de inventario detalladas.
    /// </summary>
    [HttpGet("con-stock")]
    public async Task<IActionResult> GetMaterialesConStock()
    {
        // NOTA: Esta consulta puede ser lenta si hay muchos materiales, ya que ejecuta una subconsulta por cada uno.
        // Para optimizarla en el futuro, se podría considerar un modelo de datos que almacene el stock actual directamente en la tabla de Materiales.
        var materialesConStock = await _context.Materiales
            .OrderBy(m => m.Nombre)
            .Select(m => new MaterialConStockDto
            {
                Id = m.Id,
                Nombre = m.Nombre,
                Unidad = m.Unidad,
                IsActivo = m.IsActivo, // Añadimos el estado para que el frontend lo sepa
                StockActual = _context.MovimientosInventario
                                  .Where(inv => inv.MaterialId == m.Id)
                                  .OrderByDescending(inv => inv.Fecha)
                                  .Select(inv => inv.SaldoCantidad)
                                  .FirstOrDefault() // Devuelve 0 si no hay movimientos
            })
            .ToListAsync();

        return Ok(materialesConStock);
    }

    // GET: api/Materiales/activos -> Ahora ordenado por ID
    [HttpGet("activos")]
    public async Task<IActionResult> GetMaterialesActivos()
    {
        var materiales = await _context.Materiales
            .Where(m => m.IsActivo)
            .OrderBy(m => m.Id) // <-- CAMBIO CLAVE: Ordenado por Id en lugar de Nombre
            .ToListAsync();
        return Ok(materiales);
    }

    // GET: api/Materiales/inactivos -> Ahora ordenado por ID
    [HttpGet("inactivos")]
    public async Task<IActionResult> GetMaterialesInactivos()
    {
        var materiales = await _context.Materiales
            .Where(m => !m.IsActivo)
            .OrderBy(m => m.Id) // <-- CAMBIO CLAVE: Ordenado por Id en lugar de Nombre
            .ToListAsync();
        return Ok(materiales);
    }

    // POST: api/Materiales -> Crea un nuevo material.
    /// <summary>
    /// Crea un nuevo material. Realiza una validación para evitar duplicados por nombre.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> PostMaterial([FromBody] Material material)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var materialExistente = await _context.Materiales
            .FirstOrDefaultAsync(m => m.Nombre.ToLower() == material.Nombre.ToLower());

        if (materialExistente != null)
        {
            if (materialExistente.IsActivo)
            {
                return BadRequest("Ya existe un material activo con ese nombre.");
            }
            else
            {
                // Ofrece una solución clara al usuario.
                return BadRequest("Ya existe un material con ese nombre pero está inactivo. Puede reactivarlo desde la sección de 'Inactivos'.");
            }
        }

        material.IsActivo = true; // Por defecto, todo material nuevo es activo.
        _context.Materiales.Add(material);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetMaterialesActivos), new { id = material.Id }, material);
    }

    // PUT: api/Materiales/5 -> Actualiza el nombre o la unidad de un material.
    /// <summary>
    /// Actualiza las propiedades de un material existente.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMaterial(int id, [FromBody] Material material)
    {
        if (id != material.Id)
        {
            return BadRequest("El ID de la ruta no coincide con el ID del material.");
        }

        // Validación para evitar renombrar a un nombre que ya existe.
        var nombreExistente = await _context.Materiales
            .AnyAsync(m => m.Nombre.ToLower() == material.Nombre.ToLower() && m.Id != id);

        if (nombreExistente)
        {
            return BadRequest("Ya existe otro material con ese nombre.");
        }

        _context.Entry(material).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Materiales.Any(e => e.Id == id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }
        return NoContent();
    }


    // PATCH: api/Materiales/5/desactivar -> Marca un material como inactivo (borrado lógico).
    /// <summary>
    /// Desactiva un material (borrado lógico). No se podrá usar en nuevas recetas o movimientos.
    /// </summary>
    [HttpPatch("{id}/desactivar")]
    public async Task<IActionResult> DesactivarMaterial(int id)
    {
        var material = await _context.Materiales.FindAsync(id);
        if (material == null)
        {
            return NotFound();
        }

        material.IsActivo = false;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // PATCH: api/Materiales/5/reactivar -> Marca un material como activo.
    /// <summary>
    /// Reactiva un material que estaba inactivo.
    /// </summary>
    [HttpPatch("{id}/reactivar")]
    public async Task<IActionResult> ReactivarMaterial(int id)
    {
        var material = await _context.Materiales.FindAsync(id);
        if (material == null)
        {
            return NotFound();
        }

        material.IsActivo = true;
        await _context.SaveChangesAsync();
        return NoContent();
    }



    // DELETE: api/Materiales/5 -> Elimina PERMANENTEMENTE un material y todo su historial.
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMaterialPermanentemente(int id)
    {
        var material = await _context.Materiales.FindAsync(id);
        if (material == null)
        {
            return NotFound();
        }

        // Paso 1: Eliminar de todas las recetas
        var recetasDondeAparece = _context.ProductoMateriales.Where(pm => pm.MaterialId == id);
        _context.ProductoMateriales.RemoveRange(recetasDondeAparece);

        // Paso 2: Eliminar todo el historial de inventario (Kárdex)
        var historialInventario = _context.MovimientosInventario.Where(m => m.MaterialId == id);
        _context.MovimientosInventario.RemoveRange(historialInventario);

        // Paso 3: Eliminar el material del catálogo
        _context.Materiales.Remove(material);

        await _context.SaveChangesAsync();

        return NoContent(); // Éxito
    }
}