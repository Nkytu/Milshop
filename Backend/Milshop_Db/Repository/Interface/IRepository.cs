using Milshop.Db.Model.Interface;

namespace Milshop.Db.Repository.Interface;

public interface IRepository<T> where T : class, ISoftDelete
{
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(Guid id);
    Task SoftDeleteAsync(Guid id);
}
