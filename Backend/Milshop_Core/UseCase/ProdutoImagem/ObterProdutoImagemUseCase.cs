using Milshop.Core.Services.Interface;
using Milshop.Db.Model;
using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase;

public class ObterProdutoImagemUseCase : IObterProdutoImagemUseCase
{
    private readonly IProdutoImagemRepository _produtoImagemRepository;

    public ObterProdutoImagemUseCase(IProdutoImagemRepository produtoImagemRepository)
    {
        _produtoImagemRepository = produtoImagemRepository;
    }

    public async Task<ProdutoImagem?> ExecutarAsync(Guid id)
    {
        return await _produtoImagemRepository.ObterPorIdAsync(id);
    }
}
