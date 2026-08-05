namespace Milshop.Core.Services.Interface;

public interface IAtualizarDestaquesUseCase
{
    Task ExecutarAsync(int qtdDestaques);
}
