using Milshop.Core.Converters;
using Milshop.Core.Dto.Produto;
using Milshop.Core.Dto.Shared;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase.Produto;

public class ObterTodosProdutoUseCase
{
    private readonly IProdutoRepository _produtoRepository;

    public ObterTodosProdutoUseCase(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task<PagedResult<ProdutoDto>> ExecuteAsync(
        string? pesquisa, string? categoria, string? cidade, string? tipo,
        decimal? valorMin, decimal? valorMax, int page, int pageSize)
    {
        var (items, total) = await _produtoRepository.GetPagedAsync(
            pesquisa, categoria, cidade, tipo, valorMin, valorMax, page, pageSize);

        return new PagedResult<ProdutoDto>
        {
            Items = ProdutoConverter.ToDto(items).ToList(),
            Total = total,
            Page = page,
            PageSize = pageSize
        };
    }
}
