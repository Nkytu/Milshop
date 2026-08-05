using Milshop.Core.Services.Interface;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase;

public class EnviaTokenUseCase : IEnviaTokenUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;

    public EnviaTokenUseCase(IUsuarioRepository usuarioRepository, ITokenService tokenService, IEmailService emailService)
    {
        _usuarioRepository = usuarioRepository;
        _tokenService = tokenService;
        _emailService = emailService;
    }

    public async Task ExecutarAsync(string email)
    {
        var usuario = await _usuarioRepository.ObterPorEmailAsync(email);
        if (usuario == null)
            throw new InvalidOperationException("Email não encontrado.");

        var token = _tokenService.GenerateToken(email);
        await _emailService.SendAsync(
            email,
            "Seu código de acesso - Milshop",
            $"Seu código de acesso é: {token}\n\nEle expira em 15 minutos."
        );
    }
}
