using System.ComponentModel.DataAnnotations;

namespace Milshop.Core.Dto;
public class CadastrarUsuarioDto
{
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(11)]
    public string CPF { get; set; } = string.Empty;

    [Required]
    [MaxLength(8)]
    public string DataNascimento { get; set; } = string.Empty;

    public string Sexo { get; set; } = string.Empty;

    [Required]
    [MaxLength(15)]
    public string Telefone { get; set; } = string.Empty;

    public string CEP { get; set; } = string.Empty;
    public string Rua { get; set; } = string.Empty;
    public string NumeroResidencia { get; set; } = string.Empty;
    public string Bairro { get; set;} = string.Empty;
    public string Complemento { get; set; } = string.Empty;
}