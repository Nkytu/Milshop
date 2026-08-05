using Milshop.Core.Dto;

namespace Milshop.Core.Services.Interface;

public interface IAtualizarPerfilUsuarioUseCase
{
    Task<UsuarioDto> ExecutarAsync(int id, CadastrarUsuarioDto dto);
}
