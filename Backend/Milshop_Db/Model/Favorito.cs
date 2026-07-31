using Milshop.Db.Model.Interface;

namespace Milshop.Db.Model;

public class Favorito : ISoftDelete
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string UsuarioId { get; set; } = string.Empty;
    public Guid ProdutoId { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public bool Ativo { get; set; } = true;

    public Usuario Usuario { get; set; } = null!;
    public Produto Produto { get; set; } = null!;
}
