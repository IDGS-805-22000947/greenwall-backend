using GreenWall.Api.Data;
using GreenWall.Api.Entidades;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

[Authorize(Roles = "Administrador")]
[Route("api/[controller]")]
[ApiController]
public class ProductosController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ProductosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Obtener la receta de un producto específico
    [HttpGet("{productoId}/receta")]
    public async Task<IActionResult> GetReceta(int productoId)
    {
        var receta = await _context.ProductoMateriales
            .Where(pm => pm.ProductoId == productoId)
            .Include(pm => pm.Material)
            .Select(pm => new { pm.MaterialId, pm.Material.Nombre, pm.CantidadPorM2 })
            .ToListAsync();
        return Ok(receta);
    }

    // Añadir un nuevo material a la receta de un producto
    [HttpPost("{productoId}/receta")]
    public async Task<IActionResult> AddMaterialAReceta(int productoId, [FromBody] ProductoMaterial nuevoIngrediente)
    {
        nuevoIngrediente.ProductoId = productoId;

        // Evitar duplicados
        var existe = await _context.ProductoMateriales.AnyAsync(pm => pm.ProductoId == productoId && pm.MaterialId == nuevoIngrediente.MaterialId);
        if (existe) return BadRequest("Este material ya existe en la receta.");

        _context.ProductoMateriales.Add(nuevoIngrediente);
        await _context.SaveChangesAsync();
        return Ok();
    }
}