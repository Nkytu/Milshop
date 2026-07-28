namespace Milshop.Application.DTOs.Auth;

public record RegisterRequest(
    string Email,
    string UserName,
    string NomeUsuario,
    string CPF,
    string DataNascimento,
    string Sexo,
    string Telefone,
    string CEP,
    string Rua,
    string NumeroResidencia,
    string Bairro,
    string Complemento);
