// FrontAuth.WebApp/Services/AuthService.cs
using FrontAuth.WebApp.DTOs.UsuarioDTOs;

namespace FrontAuth.WebApp.Services;

public class AuthService
{
    private readonly ApiService _api;
    public AuthService(ApiService api) => _api = api;

    public Task<AuthLoginResponseDTO?> LoginAsync(UsuarioLoginDTO dto)
        => _api.PostAsync<UsuarioLoginDTO, AuthLoginResponseDTO>("api/Auth/login", dto);

    public Task<AuthLoginResponseDTO?> RegistrarAsync(UsuarioRegisterDTO dto)
        => _api.PostAsync<UsuarioRegisterDTO, AuthLoginResponseDTO>("api/Auth/registrar", dto);
}
