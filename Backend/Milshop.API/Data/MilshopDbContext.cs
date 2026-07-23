using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Milshop.API.Entities;

namespace Milshop.API.Data;

public class MilshopDbContext : IdentityDbContext<Usuario>
{
    public DbSet<Produto> Produtos { get; set; }

    public MilshopDbContext(DbContextOptions<MilshopDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Produto>(e =>
        {
            e.Property(p => p.Preco).HasPrecision(18, 2);
        });
    }
}