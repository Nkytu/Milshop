using Milshop.Core.Dto;

namespace Milshop.Core.Services.Interface;

public interface IObterPorIdProdutoUseCase
{
    Task<ProdutoDto?> ExecutarAsync(Guid id);
}
