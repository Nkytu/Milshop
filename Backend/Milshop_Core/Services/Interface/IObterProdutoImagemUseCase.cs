using Milshop.Db.Model;

namespace Milshop.Core.Services.Interface;

public interface IObterProdutoImagemUseCase
{
    Task<ProdutoImagem?> ExecutarAsync(Guid id);
}
