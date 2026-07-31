using System.Security.Claims;

namespace Milshop.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static string GetUsuarioId(this ClaimsPrincipal principal)
    {
        var claim = principal.FindFirst(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("Token não contém o identificador do usuário.");

        return claim.Value;
    }
}
