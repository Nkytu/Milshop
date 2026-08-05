using System.ComponentModel.DataAnnotations.Schema;
using Milshop.Db.Model.Interface;

namespace Milshop.Db.Model;

[Table("tb_produtos")]
public class Produto : ISoftDelete
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public decimal Preco { get; set; } = 0;
    public int Estoque { get; set; } = 0;
    public string Categoria { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public int? UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public bool Destaque { get; set; } = false;
    public int Visualizacoes { get; set; } = 0;
    public string? Imagens { get; set; }
    public bool Ativo { get; set; } = true;
    public List<ProdutoImagem> ImagensList { get; set; } = [];
}
