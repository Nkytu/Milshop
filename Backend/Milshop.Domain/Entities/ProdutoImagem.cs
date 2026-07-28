namespace Milshop.Domain.Entities;

public class ProdutoImagem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? ProdutoId { get; set; }
    public Produto? Produto { get; set; }
    public byte[] Dados { get; set; } = [];
    public string ContentType { get; set; } = string.Empty;
}
