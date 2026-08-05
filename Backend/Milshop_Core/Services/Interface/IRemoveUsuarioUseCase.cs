namespace Milshop.Core.Services.Interface;

public interface IRemoveUsuarioUseCase
{
    Task<bool> ExecutarAsync(int id);
}
