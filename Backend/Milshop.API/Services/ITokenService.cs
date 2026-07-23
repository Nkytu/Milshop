namespace Milshop.API.Services;

public interface ITokenService
{
    string GenerateToken(string email);
    bool ValidateToken(string email, string token);
}
