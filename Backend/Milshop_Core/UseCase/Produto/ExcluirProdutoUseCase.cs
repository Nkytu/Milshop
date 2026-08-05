using Milshop.Core.Services.Interface;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase;

public class ExcluirProdutoUseCase : IExcluirProdutoUseCase
{
    private readonly IProdutoRepository _produtoRepository;

    public ExcluirProdutoUseCase(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task ExecutarAsync(Guid id, int usuarioId)
    {
        var produto = await _produtoRepository.ObterPorIdAsync(id);
        if (produto == null)
            throw new KeyNotFoundException("Produto não encontrado.");

        if (produto.UsuarioId == null || produto.UsuarioId != usuarioId)
            throw new UnauthorizedAccessException("Você não tem permissão para excluir este produto.");

        await _produtoRepository.ExcluirLogicoAsync(id);
    }
}
