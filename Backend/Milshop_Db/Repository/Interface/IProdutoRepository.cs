using Milshop.Db.Model;

namespace Milshop.Db.Repository.Interface;

public interface IProdutoRepository : IRepository<Produto>
{
    Task<(IEnumerable<Produto> Items, int Total)> GetPagedAsync(
        string? pesquisa, string? categoria, string? cidade, string? tipo,
        decimal? valorMin, decimal? valorMax, int page, int pageSize);
    Task<List<Produto>> GetDestaquesAsync();
    Task<(List<string> Categorias, List<string> Tipos)> GetFilterValuesAsync();
    Task<List<Produto>> GetByUsuarioIdAsync(string usuarioId);
    Task DeleteByUsuarioIdAsync(string usuarioId);
    Task AtualizarDestaquesAutomaticosAsync(int qtdDestaques);
}
