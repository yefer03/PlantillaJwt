using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ApiPeliculas.Modelos;
using ApiPeliculas.Modelos.Dtos;
using Microsoft.IdentityModel.Tokens;

namespace ApiPeliculas.Autenticacion;

public sealed class ServicioJwt(IConfiguration config)
{
    private readonly SymmetricSecurityKey _key = LeerClave(config);
    private readonly string _issuer = config["Jwt:Issuer"] ?? "ApiPeliculasJwt";
    private readonly string _audience = config["Jwt:Audience"] ?? "ApiPeliculasClientes";

    private static SymmetricSecurityKey LeerClave(IConfiguration config)
    {
        if (string.IsNullOrWhiteSpace(config["Jwt:Key"]))
            throw new InvalidOperationException("Configura Jwt:Key con una clave aleatoria en Base64 (ver README).");

        var key = Convert.FromBase64String(config["Jwt:Key"]!);
        if (key.Length < 32)
            throw new InvalidOperationException("Jwt:Key debe tener al menos 32 bytes aleatorios.");
        return new SymmetricSecurityKey(key);
    }

    public TokenValidationParameters ParametrosValidacion() => new()
    {
        ValidateIssuer = true,
        ValidIssuer = _issuer,
        ValidateAudience = true,
        ValidAudience = _audience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = _key,
        RequireSignedTokens = true,
        RequireExpirationTime = true,
        ValidateLifetime = true,
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
        ClockSkew = TimeSpan.FromSeconds(30)
    };

    public TokenDto Generar(Usuario usuario)
    {
        var ahora = DateTime.UtcNow;
        var expira = ahora.AddMinutes(30);
        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims:
            [
                new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString(CultureInfo.InvariantCulture)),
                new(JwtRegisteredClaimNames.UniqueName, usuario.Nombre),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
                new(JwtRegisteredClaimNames.Iat, EpochTime.GetIntDate(ahora).ToString(CultureInfo.InvariantCulture), ClaimValueTypes.Integer64)
            ],
            notBefore: ahora,
            expires: expira,
            signingCredentials: new(_key, SecurityAlgorithms.HmacSha256));

        return new(new JwtSecurityTokenHandler().WriteToken(token), "Bearer", expira);
    }
}
