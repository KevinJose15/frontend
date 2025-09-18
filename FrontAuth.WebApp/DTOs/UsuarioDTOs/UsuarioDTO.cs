// FrontAuth.WebApp/DTOs/UsuarioDTOs/UsuarioDTO.cs
namespace FrontAuth.WebApp.DTOs.UsuarioDTOs;

public class UsuarioDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Rol { get; set; }
}
