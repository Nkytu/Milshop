using Milshop.Db.Model;

namespace Milshop.Db.Repository.Interface;

public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorEmailAsync(string email);
    Task<Usuario?> ObterPorIdAsync(int id);
    Task<bool> ExisteEmailAsync(string email);
    Task CadastrarAsync(Usuario usuario);
    Task AtualizarAsync(Usuario usuario);
    Task ExcluirAsync(int id);
}
