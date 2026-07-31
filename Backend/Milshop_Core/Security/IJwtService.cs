using Milshop.Db.Model;

namespace Milshop.Core.Security;

public interface IJwtService
{
    Task<string> GenerateTokenAsync(Usuario usuario);
}
