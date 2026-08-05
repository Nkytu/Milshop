using Milshop.Core.Dto;

namespace Milshop.Core.Services.Interface;

public interface ICadastrarUsuarioUseCase
{
    Task<AuthResponseDto> ExecutarAsync(CadastrarUsuarioDto dto);
}
