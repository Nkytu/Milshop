using Microsoft.AspNetCore.Identity;
using Milshop.Core.Dto.Auth;
using Milshop.Core.Security;
using Milshop.Db.Model;
using Milshop.Db.Services.Interface;

namespace Milshop.Core.UseCase.Auth;

public class LoginWithTokenUseCase
{
    private readonly UserManager<Milshop.Db.Model.Usuario> _userManager;
    private readonly ITokenService _tokenService;
    private readonly IJwtService _jwtService;

    public LoginWithTokenUseCase(UserManager<Milshop.Db.Model.Usuario> userManager, ITokenService tokenService, IJwtService jwtService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _jwtService = jwtService;
    }

    public async Task<AuthResponse> ExecuteAsync(LoginWithTokenRequest request)
    {
        var usuario = await _userManager.FindByEmailAsync(request.Email);
        if (usuario == null)
            throw new InvalidOperationException("Email não encontrado");

        if (!_tokenService.ValidateToken(request.Email, request.Token))
            throw new UnauthorizedAccessException("Código inválido ou expirado");

        var jwt = await _jwtService.GenerateTokenAsync(usuario);
        return new AuthResponse(jwt, usuario.Email!, usuario.NomeUsuario);
    }
}
