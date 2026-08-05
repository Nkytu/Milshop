using Milshop.Core.Biz;
using Milshop.Core.Converters;
using Milshop.Core.Dto;
using Milshop.Core.Services.Interface;
using Milshop.Db.Model;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase;

public class CadastrarUsuarioUseCase : ICadastrarUsuarioUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IJwtService _jwtService;

    public CadastrarUsuarioUseCase(IUsuarioRepository usuarioRepository, IJwtService jwtService)
    {
        _usuarioRepository = usuarioRepository;
        _jwtService = jwtService;
    }

    public async Task<AuthResponseDto> ExecutarAsync(CadastrarUsuarioDto dto)
    {
        var novoUsuario = new Usuario(dto.Nome, dto.Email);
        UsuarioConverter.ApplyUpdate(novoUsuario, dto);

        if (!new CadastrarUsuarioBiz().IsValid(novoUsuario))
            throw new InvalidOperationException("Nome e e-mail são obrigatórios.");

        var emailJaExiste = await _usuarioRepository.ExisteEmailAsync(dto.Email);

        if (emailJaExiste)
        {
            throw new InvalidOperationException("Email já cadastrado.");
        }

        await _usuarioRepository.CadastrarAsync(novoUsuario);

        var token = await _jwtService.GenerateTokenAsync(novoUsuario);
        return new AuthResponseDto { Token = token, Email = novoUsuario.Email, Nome = novoUsuario.Nome };
    }
}
