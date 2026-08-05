using Milshop.Core.Converters;
using Milshop.Core.Dto;
using Milshop.Core.Services.Interface;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase;

public class ObterTodosProdutoUseCase : IObterTodosProdutoUseCase
{
    private readonly IProdutoRepository _produtoRepository;

    public ObterTodosProdutoUseCase(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task<PaginacaoDto<ProdutoDto>> ExecutarAsync(
        string? pesquisa, string? categoria, string? cidade, string? tipo,
        decimal? valorMin, decimal? valorMax, int page, int pageSize)
    {
        var (items, total) = await _produtoRepository.ObterPaginadoAsync(
            pesquisa, categoria, cidade, tipo, valorMin, valorMax, page, pageSize);

        return new PaginacaoDto<ProdutoDto>
        {
            Items = ProdutoConverter.ToDto(items).ToList(),
            Total = total,
            Page = page,
            PageSize = pageSize
        };
    }
}
