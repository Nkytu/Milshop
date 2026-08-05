using Milshop.Core.Dto;

namespace Milshop.Core.Services.Interface;

public interface IObterMeusProdutoUseCase
{
    Task<List<ProdutoDto>> ExecutarAsync(int usuarioId);
}
