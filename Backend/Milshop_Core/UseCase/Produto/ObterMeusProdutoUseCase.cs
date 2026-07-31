using Milshop.Core.Converters;
using Milshop.Core.Dto.Produto;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase.Produto;

public class ObterMeusProdutoUseCase
{
    private readonly IProdutoRepository _produtoRepository;

    public ObterMeusProdutoUseCase(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task<List<ProdutoDto>> ExecuteAsync(string usuarioId)
    {
        var produtos = await _produtoRepository.GetByUsuarioIdAsync(usuarioId);
        return ProdutoConverter.ToDto(produtos).ToList();
    }
}
