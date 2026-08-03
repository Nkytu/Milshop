using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase.Produto;

public class AtualizarDestaquesUseCase
{
    private readonly IProdutoRepository _produtoRepository;

    public AtualizarDestaquesUseCase(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task ExecuteAsync(int qtdDestaques)
    {
        await _produtoRepository.AtualizarDestaquesAutomaticosAsync(qtdDestaques);
    }
}
