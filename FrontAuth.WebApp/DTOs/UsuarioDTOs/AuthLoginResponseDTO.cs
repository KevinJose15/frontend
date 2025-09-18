// FrontAuth.WebApp/DTOs/UsuarioDTOs/AuthLoginResponseDTO.cs
namespace FrontAuth.WebApp.DTOs.UsuarioDTOs;

public class AuthLoginResponseDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public DateTime? Expira { get; set; } // opcional
}
