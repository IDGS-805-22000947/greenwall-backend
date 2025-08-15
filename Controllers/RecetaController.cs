using GreenWall.Api.Data;
using GreenWall.Api.Entidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

[Authorize(Roles = "Administrador")]
[Route("api/[controller]")]
[ApiController]
public class RecetaController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public RecetaController(ApplicationDbContext context) { _context = context; }

    // GET: api/Receta/1 -> Obtiene la receta del producto con ID 1
    [HttpGet("{productoId}")]
    public async Task<IActionResult> GetReceta(int productoId)
    {
        var receta = await _context.ProductoMateriales
            .Where(pm => pm.ProductoId == productoId)
            .Include(pm => pm.Material)
            .Select(pm => new {
                pm.MaterialId,
                pm.Material.Nombre,
                pm.Material.Unidad,
                pm.CantidadPorM2
            })
            .ToListAsync();
        return Ok(receta);
    }

    // POST: api/Receta/1 -> Añade un nuevo material a la receta
    [HttpPost("{productoId}")]
    public async Task<IActionResult> AddIngrediente(int productoId, [FromBody] IngredienteDto ingredienteDto)
    {
        var existe = await _context.ProductoMateriales.AnyAsync(pm => pm.ProductoId == productoId && pm.MaterialId == ingredienteDto.MaterialId);
        if (existe) return BadRequest("Este material ya está en la receta.");

        var nuevoIngrediente = new ProductoMaterial
        {
            ProductoId = productoId,
            MaterialId = ingredienteDto.MaterialId,
            CantidadPorM2 = ingredienteDto.CantidadPorM2
        };

        _context.ProductoMateriales.Add(nuevoIngrediente);
        await _context.SaveChangesAsync();
        return Ok();
    }

    // DELETE: api/Receta/1/material/5 -> Elimina un material de la receta
    [HttpDelete("{productoId}/material/{materialId}")]
    public async Task<IActionResult> DeleteIngrediente(int productoId, int materialId)
    {
        var ingrediente = await _context.ProductoMateriales.FirstOrDefaultAsync(pm => pm.ProductoId == productoId && pm.MaterialId == materialId);
        if (ingrediente == null) return NotFound();

        _context.ProductoMateriales.Remove(ingrediente);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}

public class IngredienteDto
{
    [Required]
    public int MaterialId { get; set; }
    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal CantidadPorM2 { get; set; }
}