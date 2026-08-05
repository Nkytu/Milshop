using Milshop.Core.Converters;
using Milshop.Core.Dto;
using Milshop.Core.Services.Interface;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase;

public class AtualizarPerfilUsuarioUseCase : IAtualizarPerfilUsuarioUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;

    public AtualizarPerfilUsuarioUseCase(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<UsuarioDto> ExecutarAsync(int id, CadastrarUsuarioDto dto)
    {
        var usuario = await _usuarioRepository.ObterPorIdAsync(id);
        if (usuario == null)
            throw new KeyNotFoundException("Usuário não encontrado.");

        UsuarioConverter.ApplyUpdate(usuario, dto);
        await _usuarioRepository.AtualizarAsync(usuario);

        return UsuarioConverter.ToDto(usuario);
    }
}
