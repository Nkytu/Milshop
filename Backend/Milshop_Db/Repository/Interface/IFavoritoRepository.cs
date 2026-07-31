using Milshop.Db.Model;

namespace Milshop.Db.Repository.Interface;

public interface IFavoritoRepository : IRepository<Favorito>
{
    Task<List<Favorito>> GetByUsuarioIdAsync(string usuarioId);
    Task<bool> ExistsAsync(string usuarioId, Guid produtoId);
    Task<Favorito?> GetByUsuarioAndProdutoAsync(string usuarioId, Guid produtoId);
}
