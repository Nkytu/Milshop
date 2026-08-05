namespace Milshop.Core.Services.Interface;

public interface IEnviaTokenUseCase
{
    Task ExecutarAsync(string email);
}
