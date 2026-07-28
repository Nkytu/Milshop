namespace Milshop.Application.DTOs.Usuario;

public record UsuarioResponse(
    string Id,
    string Email,
    string User,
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
