namespace Milshop.Core.Services.Interface;

public interface ITokenService
{
    string GenerateToken(string email);
    bool ValidateToken(string email, string token);
}