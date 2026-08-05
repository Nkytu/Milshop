using Milshop.Core.Services.Interface;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase;

public class AtualizarDestaquesUseCase : IAtualizarDestaquesUseCase
{
    private readonly IProdutoRepository _produtoRepository;

    public AtualizarDestaquesUseCase(IProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task ExecutarAsync(int qtdDestaques)
    {
        await _produtoRepository.AtualizarDestaquesAutomaticosAsync(qtdDestaques);
    }
}
