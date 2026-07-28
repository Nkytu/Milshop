namespace Milshop.Application.DTOs.Auth;

public record RegisterRequest
{
    public string Email { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public string NomeUsuario { get; init; } = string.Empty;
    public string CPF { get; init; } = string.Empty;
    public string? DataNascimento { get; init; }
    public string? Sexo { get; init; }
    public string Telefone { get; init; } = string.Empty;
    public string CEP { get; init; } = string.Empty;
    public string Rua { get; init; } = string.Empty;
    public string NumeroResidencia { get; init; } = string.Empty;
    public string Bairro { get; init; } = string.Empty;
    public string Complemento { get; init; } = string.Empty;
}
