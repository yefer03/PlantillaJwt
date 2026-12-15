using System.IdentityModel.Tokens.Jwt;
using ApiPeliculas.Autenticacion;
using ApiPeliculas.Data;
using ApiPeliculas.Modelos;
using ApiPeliculas.Modelos.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ApiPeliculas.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    ApplicationDbContext db,
    IPasswordHasher<Usuario> passwords,
    ServicioJwt jwt,
    IWebHostEnvironment env) : ControllerBase
{
    [HttpPost("registro")]
    [AllowAnonymous]
    [EnableRateLimiting("credenciales")]
    public async Task<IActionResult> Registro(CredencialesDto dto, CancellationToken ct)
    {
        // Registro abierto solo para practicar en el entorno de desarrollo.
        if (!env.IsDevelopment()) return NotFound();

        var usuario = new Usuario { Nombre = dto.Usuario, NombreNormalizado = dto.Usuario.ToUpperInvariant() };
        if (await db.Usuarios.AnyAsync(x => x.NombreNormalizado == usuario.NombreNormalizado, ct))
            return Conflict(new { mensaje = "El usuario ya existe." });

        usuario.PasswordHash = passwords.HashPassword(usuario, dto.Password);
        db.Usuarios.Add(usuario);

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Conflict(new { mensaje = "El usuario ya existe." });
        }

        return StatusCode(StatusCodes.Status201Created, new { usuario.Id, usuario.Nombre });
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("credenciales")]
    public async Task<ActionResult<TokenDto>> Login(CredencialesDto dto, CancellationToken ct)
    {
        var nombre = dto.Usuario.ToUpperInvariant();
        var usuario = await db.Usuarios.AsNoTracking().SingleOrDefaultAsync(x => x.NombreNormalizado == nombre, ct);
        if (usuario is null ||
            passwords.VerifyHashedPassword(usuario, usuario.PasswordHash, dto.Password) == PasswordVerificationResult.Failed)
            return Unauthorized(new { mensaje = "Usuario o contraseña incorrectos." });

        Response.Headers.CacheControl = "no-store";
        return Ok(jwt.Generar(usuario));
    }

    [Authorize]
    [HttpGet("perfil")]
    public IActionResult Perfil() => Ok(new
    {
        id = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value,
        usuario = User.FindFirst(JwtRegisteredClaimNames.UniqueName)?.Value
    });
}
