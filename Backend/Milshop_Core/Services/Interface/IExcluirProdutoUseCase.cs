namespace Milshop.Core.Services.Interface;

public interface IExcluirProdutoUseCase
{
    Task ExecutarAsync(Guid id, int usuarioId);
}
