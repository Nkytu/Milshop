using Milshop.Db.Model;

namespace Milshop.Db.Repository.Interface;

public interface IProdutoRepository : IRepository<Produto>
{
    Task<(IEnumerable<Produto> Items, int Total)> ObterPaginadoAsync(
        string? pesquisa, string? categoria, string? cidade, string? tipo,
        decimal? valorMin, decimal? valorMax, int page, int pageSize);
    Task<List<Produto>> ObterDestaquesAsync();
    Task<(List<string> Categorias, List<string> Tipos)> ObterValoresFiltroAsync();
    Task<List<Produto>> ObterPorUsuarioIdAsync(int usuarioId);
    Task ExcluirPorUsuarioIdAsync(int usuarioId);
    Task AtualizarDestaquesAutomaticosAsync(int qtdDestaques);
}
