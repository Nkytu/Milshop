using Milshop.Core.Biz;
using Milshop.Core.Converters;
using Milshop.Core.Dto.Produto;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase.Produto;

public class AdicionarProdutoUseCase
{
    private readonly IProdutoRepository _produtoRepository;

    public AdicionarProdutoUseCase(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task<ProdutoDto> ExecuteAsync(CreateProdutoRequest request, string usuarioId)
    {
        var produto = ProdutoConverter.ToEntity(request, usuarioId);

        if (!new AdicionarProdutoBiz().IsValid(produto))
            throw new ArgumentException("Produto inválido: verifique nome e preço.");

        await _produtoRepository.AddAsync(produto);
        return ProdutoConverter.ToDto(produto);
    }
}
