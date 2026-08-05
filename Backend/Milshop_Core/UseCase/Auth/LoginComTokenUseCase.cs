using Milshop.Core.Dto;
using Milshop.Core.Services.Interface;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase;

public class LoginComTokenUseCase : ILoginComTokenUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly ITokenService _tokenService;
    private readonly IJwtService _jwtService;

    public LoginComTokenUseCase(IUsuarioRepository usuarioRepository, ITokenService tokenService, IJwtService jwtService)
    {
        _usuarioRepository = usuarioRepository;
        _tokenService = tokenService;
        _jwtService = jwtService;
    }

    public async Task<AuthResponseDto> ExecutarAsync(LoginComTokenDto dto)
    {
        var usuario = await _usuarioRepository.ObterPorEmailAsync(dto.Email);
        if (usuario == null)
            throw new InvalidOperationException("Email não encontrado.");

        if (!_tokenService.ValidateToken(dto.Email, dto.Token))
            throw new UnauthorizedAccessException("Código inválido ou expirado.");

        var jwt = await _jwtService.GenerateTokenAsync(usuario);
        return new AuthResponseDto { Token = jwt, Email = usuario.Email, Nome = usuario.Nome };
    }
}
