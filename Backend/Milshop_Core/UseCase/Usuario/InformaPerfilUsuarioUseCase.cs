using Milshop.Core.Converters;
using Milshop.Core.Dto;
using Milshop.Core.Services.Interface;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase;

public class InformaPerfilUsuarioUseCase : IInformaPerfilUsuarioUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;

    public InformaPerfilUsuarioUseCase(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<UsuarioDto> ExecutarAsync(int id)
    {
        var usuario = await _usuarioRepository.ObterPorIdAsync(id);
        if (usuario == null)
            throw new KeyNotFoundException("Usuário não encontrado.");

        return UsuarioConverter.ToDto(usuario);
    }
}
