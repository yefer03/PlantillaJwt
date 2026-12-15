using System.ComponentModel.DataAnnotations;

namespace ApiPeliculas.Modelos.Dtos;

public sealed class CredencialesDto
{
    [Required, StringLength(100, MinimumLength = 3)]
    [RegularExpression(@"^[a-zA-Z0-9_.-]+$")]
    public string Usuario { get; init; } = "";

    [Required, StringLength(128, MinimumLength = 8)]
    public string Password { get; init; } = "";
}

public sealed record TokenDto(string AccessToken, string TokenType, DateTime ExpiresAtUtc);
