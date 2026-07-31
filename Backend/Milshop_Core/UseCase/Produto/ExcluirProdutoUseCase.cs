using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase.Produto;

public class ExcluirProdutoUseCase
{
    private readonly IProdutoRepository _produtoRepository;

    public ExcluirProdutoUseCase(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task ExecuteAsync(Guid id, string usuarioId)
    {
        var produto = await _produtoRepository.GetByIdAsync(id);
        if (produto == null)
            throw new KeyNotFoundException("Produto não encontrado");

        if (produto.UsuarioId == null || produto.UsuarioId != usuarioId)
            throw new UnauthorizedAccessException("Você não tem permissão para excluir este produto");

        await _produtoRepository.SoftDeleteAsync(id);
    }
}
