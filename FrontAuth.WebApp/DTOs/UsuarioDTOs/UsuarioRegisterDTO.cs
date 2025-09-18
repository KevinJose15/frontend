// FrontAuth.WebApp/DTOs/UsuarioDTOs/UsuarioRegisterDTO.cs
namespace FrontAuth.WebApp.DTOs.UsuarioDTOs;

public class UsuarioRegisterDTO
{
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
