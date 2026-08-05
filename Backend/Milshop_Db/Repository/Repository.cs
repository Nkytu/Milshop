using Microsoft.EntityFrameworkCore;
using Milshop.Db.Model;
using Milshop.Db.Model.Interface;
using Milshop.Db.Repository.Interface;

namespace Milshop.Db.Repository;

public class Repository<T> : IRepository<T> where T : class, ISoftDelete
{
    private readonly MilshopDbContext _context;
    private readonly DbSet<T> _dbSet;

    public Repository(MilshopDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public virtual async Task<T?> ObterPorIdAsync(Guid id)
    {
        return await _dbSet.FindAsync(id);
    }

    public virtual async Task<IEnumerable<T>> ObterTodosAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public virtual async Task AdicionarAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public virtual async Task AtualizarAsync(T entity)
    {
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }

    public virtual async Task ExcluirAsync(Guid id)
    {
        var entity = await _dbSet.FindAsync(id);
        if (entity is not null)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public virtual async Task ExcluirLogicoAsync(Guid id)
    {
        var entity = await _dbSet.FindAsync(id);
        if (entity is not null)
        {
            entity.Ativo = false;
            await _context.SaveChangesAsync();
        }
    }
}
