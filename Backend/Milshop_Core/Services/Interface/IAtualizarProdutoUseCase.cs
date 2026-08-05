using Milshop.Core.Dto;

namespace Milshop.Core.Services.Interface;

public interface IAtualizarProdutoUseCase
{
    Task<ProdutoDto> ExecutarAsync(Guid id, CriarProdutoDto dto, int usuarioId);
}
