using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Milshop.Db.Model.Interface;

namespace Milshop.Db.Model;

[Table("tb_usuario")]
public class Usuario : ISoftDelete
{
    [Key]
    [Column("id_usuario")]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("nm_email")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("nm_usuario")]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [MaxLength(11)]
    [Column("nr_cpf")]
    public string CPF { get; set; } = string.Empty;

    [Required]
    [MaxLength(8)]
    [Column("dt_nascimento")]
    public string DataNascimento { get; set; } = string.Empty;

    [Column("dm_sexo")]
    public string Sexo { get; set; } = string.Empty;

    [Required]
    [MaxLength(15)]
    [Column("nr_telefone")]
    public string Telefone { get; set; } = string.Empty;

    [Column("nr_cep")]
    public string CEP { get; set; } = string.Empty;

    [Column("nm_rua")]
    public string Rua { get; set; } = string.Empty;

    [Column("nm_numero_residencia")]
    public string NumeroResidencia { get; set; } = string.Empty;

    [Column("nm_bairro")]
    public string Bairro { get; set; } = string.Empty;

    [Column("nm_complemento")]
    public string Complemento { get; set; } = string.Empty;

    [Required]
    [Column("dm_ativo")]
    public bool Ativo { get; set; } = true;

    public Usuario(string nome, string email)
    {
        Nome = nome;
        Email = email;
    }
}
