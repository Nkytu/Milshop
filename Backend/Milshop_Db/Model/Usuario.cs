using Microsoft.AspNetCore.Identity;
using Milshop.Db.Model.Interface;

namespace Milshop.Db.Model;

public class Usuario : IdentityUser, ISoftDelete
{
    public string NomeUsuario { get; set; } = string.Empty;
    public string CPF { get; set; } = string.Empty;
    public string DataNascimento { get; set; } = string.Empty;
    public string Sexo { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string CEP { get; set; } = string.Empty;
    public string Rua { get; set; } = string.Empty;
    public string NumeroResidencia { get; set; } = string.Empty;
    public string Bairro { get; set; } = string.Empty;
    public string Complemento { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;
}
