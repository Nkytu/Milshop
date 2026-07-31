using Milshop.Db.Repository.Interface;

namespace Milshop.Core.UseCase.ProdutoImagem;

public class ObterProdutoImagemUseCase
{
    private readonly IProdutoImagemRepository _produtoImagemRepository;

    public ObterProdutoImagemUseCase(IProdutoImagemRepository produtoImagemRepository)
    {
        _produtoImagemRepository = produtoImagemRepository;
    }

    public async Task<Milshop.Db.Model.ProdutoImagem?> ExecuteAsync(Guid id)
    {
        return await _produtoImagemRepository.GetByIdAsync(id);
    }
}
