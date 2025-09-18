namespace FrontAuth.WebApp.DTOs.UsuarioDTOs;

public class RegisterResponseDTO
{
    public bool Ok { get; set; }
    public string? Message { get; set; }
    public UsuarioDTO Usuario { get; set; } = new();
}
