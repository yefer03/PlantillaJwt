using System.ComponentModel.DataAnnotations;

namespace ApiPeliculas.Modelos;

public sealed class Usuario
{
    public int Id { get; set; }
    [MaxLength(100)] public string Nombre { get; set; } = "";
    [MaxLength(100)] public string NombreNormalizado { get; set; } = "";
    [MaxLength(512)] public string PasswordHash { get; set; } = "";
}
