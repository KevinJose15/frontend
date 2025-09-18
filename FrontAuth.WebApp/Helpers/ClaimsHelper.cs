// FrontAuth.WebApp/Helpers/ClaimsHelper.cs
using System.Security.Claims;
using FrontAuth.WebApp.DTOs.UsuarioDTOs;

namespace FrontAuth.WebApp.Helpers;

public static class ClaimsHelper
{
    public const string TokenClaimType = "Token";

    public static ClaimsIdentity BuildIdentity(AuthLoginResponseDTO auth)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, auth.Id.ToString()),
            new Claim(ClaimTypes.Name, auth.Nombre ?? string.Empty),
            new Claim(ClaimTypes.Email, auth.Email ?? string.Empty),
            new Claim(TokenClaimType, auth.Token ?? string.Empty)
        };

        if (!string.IsNullOrWhiteSpace(auth.Rol))
            claims.Add(new Claim(ClaimTypes.Role, auth.Rol));

        return new ClaimsIdentity(claims, "AuthCookie");
    }

    public static string? GetToken(ClaimsPrincipal user)
        => user.Claims.FirstOrDefault(c => c.Type == TokenClaimType)?.Value;
}
