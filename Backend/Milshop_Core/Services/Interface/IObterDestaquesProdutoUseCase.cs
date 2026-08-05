using Milshop.Core.Dto;

namespace Milshop.Core.Services.Interface;

public interface IObterDestaquesProdutoUseCase
{
    Task<List<ProdutoDto>> ExecutarAsync();
}
