using Microsoft.AspNetCore.Identity;
using Milshop.Core.Dto.Auth;
using Milshop.Db.Model;
using Milshop.Db.Services.Interface;

namespace Milshop.Core.UseCase.Auth;

public class SendTokenUseCase
{
    private readonly UserManager<Milshop.Db.Model.Usuario> _userManager;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;

    public SendTokenUseCase(UserManager<Milshop.Db.Model.Usuario> userManager, ITokenService tokenService, IEmailService emailService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
        _emailService = emailService;
    }

    public async Task ExecuteAsync(SendTokenRequest request)
    {
        var usuario = await _userManager.FindByEmailAsync(request.Email);
        if (usuario == null)
            throw new InvalidOperationException("Email não encontrado");

        var token = _tokenService.GenerateToken(request.Email);
        await _emailService.SendAsync(
            request.Email,
            "Seu código de acesso - Milshop",
            $"Seu código de acesso é: {token}\n\nEle expira em 15 minutos."
        );
    }
}
