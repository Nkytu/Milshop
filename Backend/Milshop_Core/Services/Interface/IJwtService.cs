using Milshop.Db.Model;

namespace Milshop.Core.Services.Interface;

public interface IJwtService
{
    Task<string> GenerateTokenAsync(Usuario usuario);
}