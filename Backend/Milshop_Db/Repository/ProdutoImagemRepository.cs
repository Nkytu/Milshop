using Milshop.Db.Model;
using Milshop.Db.Repository.Interface;

namespace Milshop.Db.Repository;

public class ProdutoImagemRepository : Repository<ProdutoImagem>, IProdutoImagemRepository
{
    public ProdutoImagemRepository(MilshopDbContext context) : base(context)
    {
    }
}
