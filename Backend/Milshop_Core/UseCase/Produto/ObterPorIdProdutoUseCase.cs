using Milshop.Core.Converters;
using Milshop.Core.Dto.Produto;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase.Produto;

public class ObterPorIdProdutoUseCase
{
    private readonly IProdutoRepository _produtoRepository;

    public ObterPorIdProdutoUseCase(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task<ProdutoDto?> ExecuteAsync(Guid id)
    {
        var produto = await _produtoRepository.GetByIdAsync(id);
        return produto is null ? null : ProdutoConverter.ToDto(produto);
    }
}
