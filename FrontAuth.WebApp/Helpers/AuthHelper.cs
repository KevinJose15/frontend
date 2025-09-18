// FrontAuth.WebApp/Helpers/AuthHelper.cs
using System.Security.Claims;

namespace FrontAuth.WebApp.Helpers
{
    public static class AuthHelper
    {
        public static string ObtenerToken(ClaimsPrincipal user)
            => user.FindFirstValue(ClaimsHelper.TokenClaimType) ?? string.Empty;
    }
}
