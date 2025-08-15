using GreenWall.Api.Data;
using GreenWall.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

[Authorize(Roles = "Administrador")]
[Route("api/[controller]")]
[ApiController]
public class InventarioController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IInventarioService _inventarioService;

    public InventarioController(ApplicationDbContext context, IInventarioService inventarioService)
    {
        _context = context;
        _inventarioService = inventarioService;
    }

    [HttpGet("{materialId}")]
    public async Task<IActionResult> GetHistorialMaterial(int materialId)
    {
        var historial = await _context.MovimientosInventario
            .Where(m => m.MaterialId == materialId)
            .OrderBy(m => m.Fecha)
            .ToListAsync();
        return Ok(historial);
    }

    [HttpPost("entrada")]
    public async Task<IActionResult> RegistrarEntrada([FromBody] EntradaDto entradaDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        await _inventarioService.RegistrarEntrada(entradaDto.MaterialId, entradaDto.Cantidad, entradaDto.CostoUnitario);
        return Ok(new { message = "Entrada registrada." });
    }
}