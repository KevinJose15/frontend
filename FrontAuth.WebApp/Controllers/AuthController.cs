// FrontAuth.WebApp/Controllers/AuthController.cs
using FrontAuth.WebApp.DTOs.UsuarioDTOs;
using FrontAuth.WebApp.Helpers;
using FrontAuth.WebApp.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FrontAuth.WebApp.Controllers;

public class AuthController : Controller
{
    // Debe coincidir con el registrado en Program.cs
    private const string CookieScheme = "AuthCookie";

    private readonly AuthService _auth;

    public AuthController(AuthService auth) => _auth = auth;

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login() => View(new UsuarioLoginDTO());

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Login(UsuarioLoginDTO dto)
    {
        if (!ModelState.IsValid) return View(dto);

        try
        {
            var result = await _auth.LoginAsync(dto);
            if (result is null || string.IsNullOrWhiteSpace(result.Token))
            {
                ModelState.AddModelError(string.Empty, "Credenciales inválidas.");
                return View(dto);
            }

            var identity = ClaimsHelper.BuildIdentity(result);

            await HttpContext.SignInAsync(
                CookieScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    // Evitamos DateTime? -> ToUniversalTime(). Usamos expiración fija de 60 min.
                    ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(60)
                });

            return RedirectToAction("Index", "Home");
        }
        catch (HttpRequestException ex)
        {
            ModelState.AddModelError(string.Empty, $"No pude autenticar: {ex.Message}");
            return View(dto);
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, $"Error inesperado: {ex.Message}");
            return View(dto);
        }
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Registrar() => View(new UsuarioRegisterDTO());

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Registrar(UsuarioRegisterDTO dto)
    {
        if (!ModelState.IsValid) return View(dto);

        try
        {
            // 1) Registro en API
            var created = await _auth.RegistrarAsync(dto);

            // 2) Auto-login con las mismas credenciales
            var login = await _auth.LoginAsync(new UsuarioLoginDTO { Email = dto.Email, Password = dto.Password });
            if (login is not null && !string.IsNullOrWhiteSpace(login.Token))
            {
                var identity = ClaimsHelper.BuildIdentity(login);

                await HttpContext.SignInAsync(
                    CookieScheme,
                    new ClaimsPrincipal(identity),
                    new AuthenticationProperties
                    {
                        IsPersistent = true,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(60)
                    });

                return RedirectToAction("Index", "Home");
            }

            // 3) Si no hubo auto-login, redirigimos al login con feedback
            TempData["RegOk"] = "Cuenta creada. Inicia sesión.";
            return RedirectToAction(nameof(Login));
        }
        catch (HttpRequestException ex)
        {
            ModelState.AddModelError(string.Empty, $"No pude conectar con la API de Auth: {ex.Message}");
            return View(dto);
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, $"Error inesperado: {ex.Message}");
            return View(dto);
        }
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieScheme);
        return RedirectToAction(nameof(Login));
    }
}
