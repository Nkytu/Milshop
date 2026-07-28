namespace Milshop.Domain.Entities;

public class Favorito
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string UsuarioId { get; set; } = string.Empty;
    public Guid ProdutoId { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public Usuario Usuario { get; set; } = null!;
    public Produto Produto { get; set; } = null!;
}
