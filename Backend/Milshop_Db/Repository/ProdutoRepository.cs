using Microsoft.EntityFrameworkCore;
using Milshop.Db.Model;
using Milshop.Db.Repository.Interface;

namespace Milshop.Db.Repository;

public class ProdutoRepository : Repository<Produto>, IProdutoRepository
{
    private readonly MilshopDbContext _context;

    public ProdutoRepository(MilshopDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<(IEnumerable<Produto> Items, int Total)> ObterPaginadoAsync(
        string? pesquisa, string? categoria, string? cidade, string? tipo,
        decimal? valorMin, decimal? valorMax, int page, int pageSize)
    {
        var query = ApplyFilters(_context.Produtos.Where(p => p.Ativo), pesquisa, categoria, cidade, tipo, valorMin, valorMax);

        var total = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<List<Produto>> ObterDestaquesAsync()
    {
        return await _context.Produtos
            .Where(p => p.Ativo && p.Destaque)
            .OrderBy(p => p.Nome)
            .Take(8)
            .ToListAsync();
    }

    public async Task AtualizarDestaquesAutomaticosAsync(int qtdDestaques)
    {
        var idsDestaque = await _context.Produtos
            .Where(p => p.Ativo)
            .OrderByDescending(p => p.Visualizacoes)
            .Take(qtdDestaques)
            .Select(p => p.Id)
            .ToListAsync();

        var produtos = await _context.Produtos
            .Where(p => p.Ativo)
            .ToListAsync();

        foreach (var produto in produtos)
            produto.Destaque = idsDestaque.Contains(produto.Id);

        await _context.SaveChangesAsync();
    }

    public async Task<(List<string> Categorias, List<string> Tipos)> ObterValoresFiltroAsync()
    {
        var categorias = await _context.Produtos
            .Where(p => p.Ativo && p.Categoria != null && p.Categoria != string.Empty)
            .Select(p => p.Categoria)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();

        var tipos = await _context.Produtos
            .Where(p => p.Ativo && p.Tipo != null && p.Tipo != string.Empty)
            .Select(p => p.Tipo)
            .Distinct()
            .OrderBy(t => t)
            .ToListAsync();

        return (categorias, tipos);
    }

    public async Task<List<Produto>> ObterPorUsuarioIdAsync(int usuarioId)
    {
        return await _context.Produtos
            .Where(p => p.UsuarioId == usuarioId && p.Ativo)
            .ToListAsync();
    }

    public async Task ExcluirPorUsuarioIdAsync(int usuarioId)
    {
        var produtos = await _context.Produtos
            .Where(p => p.UsuarioId == usuarioId)
            .Include(p => p.ImagensList)
            .ToListAsync();

        if (produtos.Count == 0) return;

        var imagens = produtos.SelectMany(p => p.ImagensList).ToList();
        if (imagens.Count > 0)
            _context.ProdutoImagens.RemoveRange(imagens);

        _context.Produtos.RemoveRange(produtos);
        await _context.SaveChangesAsync();
    }

    public override async Task<Produto?> ObterPorIdAsync(Guid id)
    {
        var produto = await _context.Produtos
            .Where(p => p.Ativo)
            .Include(p => p.Usuario)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (produto is not null)
        {
            produto.Visualizacoes++;
            await _context.SaveChangesAsync();
        }

        return produto;
    }

    private static IQueryable<Produto> ApplyFilters(
        IQueryable<Produto> query,
        string? pesquisa, string? categoria, string? cidade, string? tipo,
        decimal? valorMin, decimal? valorMax)
    {
        if (!string.IsNullOrWhiteSpace(pesquisa))
            query = query.Where(p => p.Nome.Contains(pesquisa) || p.Descricao.Contains(pesquisa));

        if (!string.IsNullOrWhiteSpace(categoria))
            query = query.Where(p => p.Categoria == categoria);

        if (!string.IsNullOrWhiteSpace(cidade))
            query = query.Where(p => p.Cidade == cidade);

        if (!string.IsNullOrWhiteSpace(tipo))
            query = query.Where(p => p.Tipo == tipo);

        if (valorMin.HasValue)
            query = query.Where(p => p.Preco >= valorMin.Value);

        if (valorMax.HasValue)
            query = query.Where(p => p.Preco <= valorMax.Value);

        return query;
    }
}
