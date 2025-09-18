// FrontAuth.WebApp/Controllers/UsuarioController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FrontAuth.WebApp.Helpers;
using FrontAuth.WebApp.Services;
using FrontAuth.WebApp.DTOs.UsuarioDTOs;

namespace FrontAuth.WebApp.Controllers;

[Authorize]
public class UsuarioController : Controller
{
    private readonly ApiService _api;
    public UsuarioController(ApiService api) => _api = api;

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var token = AuthHelper.ObtenerToken(User);
        var usuarios = await _api.GetAllAsync<UsuarioDTO>("api/User/usuarios", token);
        return View(usuarios);
    }
}
