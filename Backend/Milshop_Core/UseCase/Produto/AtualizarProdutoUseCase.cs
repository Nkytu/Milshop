using Milshop.Core.Converters;
using Milshop.Core.Dto;
using Milshop.Core.Services.Interface;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase;

public class AtualizarProdutoUseCase : IAtualizarProdutoUseCase
{
    private readonly IProdutoRepository _produtoRepository;

    public AtualizarProdutoUseCase(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task<ProdutoDto> ExecutarAsync(Guid id, CriarProdutoDto dto, int usuarioId)
    {
        var produto = await _produtoRepository.ObterPorIdAsync(id);
        if (produto == null)
            throw new KeyNotFoundException("Produto não encontrado.");

        if (produto.UsuarioId == null || produto.UsuarioId != usuarioId)
            throw new UnauthorizedAccessException("Você não tem permissão para editar este produto.");

        ProdutoConverter.ApplyUpdate(produto, dto);
        await _produtoRepository.AtualizarAsync(produto);
        return ProdutoConverter.ToDto(produto);
    }
}
