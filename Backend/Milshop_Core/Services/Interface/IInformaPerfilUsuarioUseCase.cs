using Milshop.Core.Dto;

namespace Milshop.Core.Services.Interface;

public interface IInformaPerfilUsuarioUseCase
{
    Task<UsuarioDto> ExecutarAsync(int id);
}
