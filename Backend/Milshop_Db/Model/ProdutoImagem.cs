using System.ComponentModel.DataAnnotations.Schema;
using Milshop.Db.Model.Interface;

namespace Milshop.Db.Model;

[Table("tb_produto_imagens")]
public class ProdutoImagem : ISoftDelete
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? ProdutoId { get; set; }
    public Produto? Produto { get; set; }
    public byte[] Dados { get; set; } = [];
    public string ContentType { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;
}
