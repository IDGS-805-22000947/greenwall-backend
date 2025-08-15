using GreenWall.Api.Data;
using GreenWall.Api.DTOs;
using GreenWall.Api.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

// Se quita el [Authorize] a nivel de controlador para permitir el endpoint público
[Route("api/[controller]")]
[ApiController]
public class CotizacionController : ControllerBase
{
    private readonly ICotizacionService _cotizacionService;
    private readonly IInventarioService _inventarioService;
    private readonly ApplicationDbContext _context;

    public CotizacionController(
        ICotizacionService cotizacionService,
        ApplicationDbContext context,
        IInventarioService inventarioService)
    {
        _cotizacionService = cotizacionService;
        _context = context;
        _inventarioService = inventarioService;
    }

    // ✨--- ENDPOINTS ACTUALIZADOS Y NUEVOS ---✨

    // ENDPOINT PÚBLICO: Cualquiera puede usarlo para calcular un estimado.
    [HttpPost("previsualizar")]
    public async Task<IActionResult> Previsualizar([FromBody] CotizacionPeticionDto peticion)
    {
        try
        {
            var resultado = await _cotizacionService.PrevisualizarCotizacion(peticion);
            return Ok(resultado);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // ENDPOINT PROTEGIDO: Solo usuarios logueados pueden confirmar y guardar una cotización.
    [HttpPost("confirmar")]
    [Authorize]
    public async Task<IActionResult> Confirmar([FromBody] CotizacionPeticionDto peticion)
    {
        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(usuarioId))
        {
            return Unauthorized("No se pudo identificar al usuario.");
        }

        try
        {
            await _cotizacionService.ConfirmarCotizacion(peticion, usuarioId);
            return Ok(new { message = "Cotización confirmada y enviada al administrador." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // ENDPOINT PROTEGIDO: Un cliente logueado puede ver su propio historial de cotizaciones.
    [HttpGet("mis-cotizaciones")]
    [Authorize]
    public async Task<IActionResult> GetMisCotizaciones()
    {
        var usuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(usuarioId)) return Unauthorized();

        var cotizaciones = await _context.Cotizaciones
            .Where(c => c.UsuarioId == usuarioId)
            .OrderByDescending(c => c.FechaCreacion)
            .ToListAsync();

        return Ok(cotizaciones);
    }

    // --- ENDPOINTS DE ADMINISTRADOR (Se mantienen igual) ---

    // GET api/Cotizacion/todas -> El admin ve todas las cotizaciones.
    [HttpGet("todas")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> GetAllCotizaciones()
    {
        var cotizaciones = await _context.Cotizaciones.Include(c => c.Usuario)
            .OrderByDescending(c => c.FechaCreacion).ToListAsync();
        return Ok(cotizaciones);
    }

    // POST api/Cotizacion/{id}/aprobar -> El admin aprueba y genera la salida de inventario.
    [HttpPost("{id}/aprobar")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> AprobarCotizacion(int id)
    {
        var cotizacion = await _context.Cotizaciones.FindAsync(id);
        if (cotizacion == null) return NotFound();

        try
        {
            await _inventarioService.RegistrarSalidaPorCotizacion(cotizacion);
            cotizacion.Estatus = "Aprobada";
            await _context.SaveChangesAsync();
            return Ok(new { message = "Cotización aprobada y salida de inventario registrada." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // POST api/Cotizacion/{id}/rechazar -> El admin rechaza y guarda el motivo.
    [HttpPost("{id}/rechazar")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> RechazarCotizacion(int id, [FromBody] RechazoDto rechazoDto)
    {
        var cotizacion = await _context.Cotizaciones.FindAsync(id);
        if (cotizacion == null) return NotFound();

        cotizacion.Estatus = "Rechazada";
        cotizacion.MotivoRechazo = rechazoDto.Motivo;
        await _context.SaveChangesAsync();
        return Ok(new { message = "Cotización rechazada." });
    }
}