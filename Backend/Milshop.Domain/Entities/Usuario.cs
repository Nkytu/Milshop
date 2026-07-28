using Microsoft.AspNetCore.Identity;

namespace Milshop.Domain.Entities;

public class Usuario : IdentityUser
{
    public string NomeUsuario { get; set; } = string.Empty;
    public string User { get; set; } = string.Empty;
    public string CPF { get; set; } = string.Empty;
    public string DataNascimento { get; set; } = string.Empty;
    public string Sexo { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string CEP { get; set; } = string.Empty;
    public string Rua { get; set; } = string.Empty;
    public string NumeroResidencia { get; set; } = string.Empty;
    public string Bairro { get; set; } = string.Empty;
    public string Complemento { get; set; } = string.Empty;
    public string ContatoOpcional { get; set; } = string.Empty;
}
