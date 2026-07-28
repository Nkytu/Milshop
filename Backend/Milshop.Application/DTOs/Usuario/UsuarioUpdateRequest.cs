namespace Milshop.Application.DTOs.Usuario;

public record UsuarioUpdateRequest(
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
