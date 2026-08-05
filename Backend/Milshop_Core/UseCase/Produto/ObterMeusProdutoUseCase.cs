using Milshop.Core.Converters;
using Milshop.Core.Dto;
using Milshop.Core.Services.Interface;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase;

public class ObterMeusProdutoUseCase : IObterMeusProdutoUseCase
{
    private readonly IProdutoRepository _produtoRepository;

    public ObterMeusProdutoUseCase(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task<List<ProdutoDto>> ExecutarAsync(int usuarioId)
    {
        var produtos = await _produtoRepository.ObterPorUsuarioIdAsync(usuarioId);
        return ProdutoConverter.ToDto(produtos).ToList();
    }
}
