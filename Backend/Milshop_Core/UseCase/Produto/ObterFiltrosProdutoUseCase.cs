using Milshop.Core.Dto.Produto;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase.Produto;

public class ObterFiltrosProdutoUseCase
{
    private readonly IProdutoRepository _produtoRepository;

    public ObterFiltrosProdutoUseCase(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task<FilterValuesResponse> ExecuteAsync()
    {
        var (categorias, tipos) = await _produtoRepository.GetFilterValuesAsync();
        return new FilterValuesResponse(categorias, tipos);
    }
}
