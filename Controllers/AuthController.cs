using GreenWall.Api.Entidades;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

// DTOs para el AuthController
public class LoginDto { public string Email { get; set; } public string Password { get; set; } }
public class RegistroDto { public string Email { get; set; } public string Password { get; set; } public string NombreCompleto { get; set; } }

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly UserManager<Usuario> _userManager;
    private readonly IConfiguration _configuration;

    public AuthController(UserManager<Usuario> userManager, IConfiguration configuration)
    {
        _userManager = userManager;
        _configuration = configuration;
    }

    [HttpPost("registro")]
    public async Task<IActionResult> Registro([FromBody] RegistroDto registroDto)
    {
        var usuarioExistente = await _userManager.FindByEmailAsync(registroDto.Email);
        if (usuarioExistente != null) return BadRequest("El correo electrónico ya está en uso.");

        var nuevoUsuario = new Usuario
        {
            UserName = registroDto.Email,
            Email = registroDto.Email,
            NombreCompleto = registroDto.NombreCompleto
        };

        var resultado = await _userManager.CreateAsync(nuevoUsuario, registroDto.Password);
        if (!resultado.Succeeded) return BadRequest(resultado.Errors);

        // Por defecto, todo nuevo registro es un "Cliente"
        await _userManager.AddToRoleAsync(nuevoUsuario, "Cliente");

        return Ok(new { message = "Usuario registrado exitosamente." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var usuario = await _userManager.FindByEmailAsync(loginDto.Email);
        if (usuario == null || !await _userManager.CheckPasswordAsync(usuario, loginDto.Password))
        {
            return Unauthorized("Credenciales inválidas.");
        }

        var roles = await _userManager.GetRolesAsync(usuario);
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id),
            new Claim(JwtRegisteredClaimNames.Sub, usuario.UserName),
            new Claim(JwtRegisteredClaimNames.Email, usuario.Email),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        foreach (var rol in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, rol)); // <-- AÑADIMOS EL ROL AL TOKEN
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.Now.AddDays(Convert.ToDouble(_configuration["Jwt:ExpireDays"] ?? "1"));

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: creds
        );

        return Ok(new
        {
            token = new JwtSecurityTokenHandler().WriteToken(token),
            expiration = expires
        });
    }
}