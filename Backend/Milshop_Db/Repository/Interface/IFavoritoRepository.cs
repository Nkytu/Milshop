using Milshop.Db.Model;

namespace Milshop.Db.Repository.Interface;

public interface IFavoritoRepository : IRepository<Favorito>
{
    Task<List<Favorito>> ObterPorUsuarioIdAsync(int usuarioId);
    Task<bool> ExisteAsync(int usuarioId, Guid produtoId);
    Task<Favorito?> ObterPorUsuarioEProdutoAsync(int usuarioId, Guid produtoId);
}
