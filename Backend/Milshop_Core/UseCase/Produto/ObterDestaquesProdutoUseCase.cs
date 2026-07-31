using Milshop.Core.Converters;
using Milshop.Core.Dto.Produto;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase.Produto;

public class ObterDestaquesProdutoUseCase
{
    private readonly IProdutoRepository _produtoRepository;

    public ObterDestaquesProdutoUseCase(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task<List<ProdutoDto>> ExecuteAsync()
    {
        var produtos = await _produtoRepository.GetDestaquesAsync();
        return ProdutoConverter.ToDto(produtos).ToList();
    }
}
