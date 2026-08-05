namespace Milshop.Core.Services.Interface;

public interface IAdicionarFavoritoUseCase
{
    Task ExecutarAsync(int usuarioId, Guid produtoId);
}
