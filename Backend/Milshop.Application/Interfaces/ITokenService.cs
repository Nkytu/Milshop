namespace Milshop.Application.Interfaces;

public interface ITokenService
{
    string GenerateToken(string email);
    bool ValidateToken(string email, string token);
}
