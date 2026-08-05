using Milshop.Core.Biz;
using Milshop.Core.Converters;
using Milshop.Core.Dto;
using Milshop.Core.Services.Interface;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase;

public class AdicionarProdutoUseCase : IAdicionarProdutoUseCase
{
    private readonly IProdutoRepository _produtoRepository;

    public AdicionarProdutoUseCase(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task<ProdutoDto> ExecutarAsync(CriarProdutoDto dto, int usuarioId)
    {
        var produto = ProdutoConverter.ToEntity(dto, usuarioId);

        if (!new AdicionarProdutoBiz().IsValid(produto))
            throw new ArgumentException(string.Join("; ", new AdicionarProdutoBiz().GetErrors()));

        await _produtoRepository.AdicionarAsync(produto);
        return ProdutoConverter.ToDto(produto);
    }
}
