using Milshop.Core.Dto;

namespace Milshop.Core.Services.Interface;

public interface IAdicionarProdutoUseCase
{
    Task<ProdutoDto> ExecutarAsync(CriarProdutoDto dto, int usuarioId);
}
