using Milshop.Core.Dto;
using Milshop.Core.Services.Interface;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase;

public class ObterFiltrosProdutoUseCase : IObterFiltrosProdutoUseCase
{
    private readonly IProdutoRepository _produtoRepository;

    public ObterFiltrosProdutoUseCase(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task<FiltroPesquisarDto> ExecutarAsync()
    {
        var (categorias, tipos) = await _produtoRepository.ObterValoresFiltroAsync();
        return new FiltroPesquisarDto { Categorias = categorias, Tipos = tipos };
    }
}
