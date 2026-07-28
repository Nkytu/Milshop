using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Milshop.Domain.Entities;

namespace Milshop.Infrastructure.Data;

public class MilshopDbContext : IdentityDbContext<Usuario>
{
    public DbSet<Produto> Produtos { get; set; }
    public DbSet<ProdutoImagem> ProdutoImagens { get; set; }
    public DbSet<Favorito> Favoritos { get; set; }

    public MilshopDbContext(DbContextOptions<MilshopDbContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Produto>(e =>
        {
            e.Property(p => p.Preco).HasPrecision(18, 2);
            e.HasOne(p => p.Usuario)
             .WithMany()
             .HasForeignKey(p => p.UsuarioId)
             .OnDelete(DeleteBehavior.SetNull);
            e.HasMany(p => p.ImagensList)
             .WithOne(i => i.Produto)
             .HasForeignKey(i => i.ProdutoId)
             .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<ProdutoImagem>(e =>
        {
            e.Property(i => i.Dados).HasColumnType("varbinary(max)");
        });

        builder.Entity<Favorito>(e =>
        {
            e.HasIndex(f => new { f.UsuarioId, f.ProdutoId }).IsUnique();
            e.HasOne(f => f.Usuario)
             .WithMany()
             .HasForeignKey(f => f.UsuarioId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(f => f.Produto)
             .WithMany()
             .HasForeignKey(f => f.ProdutoId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
