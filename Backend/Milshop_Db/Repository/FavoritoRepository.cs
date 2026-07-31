using Microsoft.EntityFrameworkCore;
using Milshop.Db.Model;
using Milshop.Db.Repository.Interface;

namespace Milshop.Db.Repository;

public class FavoritoRepository : Repository<Favorito>, IFavoritoRepository
{
    private readonly MilshopDbContext _context;

    public FavoritoRepository(MilshopDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<List<Favorito>> GetByUsuarioIdAsync(string usuarioId)
    {
        return await _context.Favoritos
            .Where(f => f.UsuarioId == usuarioId && f.Ativo)
            .Include(f => f.Produto)
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(string usuarioId, Guid produtoId)
    {
        return await _context.Favoritos
            .AnyAsync(f => f.UsuarioId == usuarioId && f.ProdutoId == produtoId && f.Ativo);
    }

    public async Task<Favorito?> GetByUsuarioAndProdutoAsync(string usuarioId, Guid produtoId)
    {
        return await _context.Favoritos
            .FirstOrDefaultAsync(f => f.UsuarioId == usuarioId && f.ProdutoId == produtoId && f.Ativo);
    }
}
