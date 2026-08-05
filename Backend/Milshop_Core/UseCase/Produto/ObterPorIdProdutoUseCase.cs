using Milshop.Core.Converters;
using Milshop.Core.Dto;
using Milshop.Core.Services.Interface;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase;

public class ObterPorIdProdutoUseCase : IObterPorIdProdutoUseCase
{
    private readonly IProdutoRepository _produtoRepository;

    public ObterPorIdProdutoUseCase(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task<ProdutoDto?> ExecutarAsync(Guid id)
    {
        var produto = await _produtoRepository.ObterPorIdAsync(id);
        return produto is null ? null : ProdutoConverter.ToDto(produto);
    }
}
