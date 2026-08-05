namespace Milshop.Core.Services.Interface;

public interface IRemoverFavoritoUseCase
{
    Task ExecutarAsync(int usuarioId, Guid produtoId);
}
