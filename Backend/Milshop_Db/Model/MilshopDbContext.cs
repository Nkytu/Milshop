using Microsoft.EntityFrameworkCore;

namespace Milshop.Db.Model;

public class MilshopDbContext : DbContext
{   
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Produto> Produtos { get; set; }
    public DbSet<ProdutoImagem> ProdutoImagens { get; set; }
    public DbSet<Favorito> Favoritos { get; set; }

    public MilshopDbContext()
    {
        
    }

    public MilshopDbContext(DbContextOptions<MilshopDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                "Server=MS211.MILTEC.LOCAL,1434; Database=milshop2_dev; Integrated Security=True; TrustServerCertificate=True;"
            );
        }
    }

}
