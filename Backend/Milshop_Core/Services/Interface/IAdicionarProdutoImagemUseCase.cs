using Milshop.Db.Model;

namespace Milshop.Core.Services.Interface;

public interface IAdicionarProdutoImagemUseCase
{
    Task<ProdutoImagem> ExecutarAsync(byte[] dados, string contentType);
}
