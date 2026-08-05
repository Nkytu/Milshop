using Milshop.Core.Converters;
using Milshop.Core.Dto;
using Milshop.Core.Services.Interface;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase;

public class ObterDestaquesProdutoUseCase : IObterDestaquesProdutoUseCase
{
    private readonly IProdutoRepository _produtoRepository;

    public ObterDestaquesProdutoUseCase(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task<List<ProdutoDto>> ExecutarAsync()
    {
        var produtos = await _produtoRepository.ObterDestaquesAsync();
        return ProdutoConverter.ToDto(produtos).ToList();
    }
}
