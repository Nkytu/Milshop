using System.Security.Claims;

namespace Milshop.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static int GetUsuarioId(this ClaimsPrincipal principal)
    {
        var claim = principal.FindFirst(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("Token não contém o identificador do usuário.");

        if (!int.TryParse(claim.Value, out var id))
            throw new InvalidOperationException("Identificador do usuário inválido.");

        return id;
    }
}
