using Milshop.Core.Converters;
using Milshop.Core.Dto.Produto;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase.Produto;

public class AtualizarProdutoUseCase
{
    private readonly IProdutoRepository _produtoRepository;

    public AtualizarProdutoUseCase(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task<ProdutoDto> ExecuteAsync(Guid id, CreateProdutoRequest request, string usuarioId)
    {
        var produto = await _produtoRepository.GetByIdAsync(id);
        if (produto == null)
            throw new KeyNotFoundException("Produto não encontrado");

        if (produto.UsuarioId == null || produto.UsuarioId != usuarioId)
            throw new UnauthorizedAccessException("Você não tem permissão para editar este produto");

        ProdutoConverter.ApplyUpdate(produto, request);
        await _produtoRepository.UpdateAsync(produto);
        return ProdutoConverter.ToDto(produto);
    }
}
