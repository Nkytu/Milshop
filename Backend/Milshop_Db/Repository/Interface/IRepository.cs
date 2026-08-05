using Milshop.Db.Model.Interface;

namespace Milshop.Db.Repository.Interface;

public interface IRepository<T> where T : class, ISoftDelete
{
    Task<T?> ObterPorIdAsync(Guid id);
    Task<IEnumerable<T>> ObterTodosAsync();
    Task AdicionarAsync(T entity);
    Task AtualizarAsync(T entity);
    Task ExcluirAsync(Guid id);
    Task ExcluirLogicoAsync(Guid id);
}
