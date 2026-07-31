using Milshop.Db.Model;

namespace Milshop.Core.Biz;

public class AdicionarProdutoBiz
{
    private Produto _entity = null!;

    public bool IsValid(Produto entity)
    {
        _entity = entity;
        return NomeNotNull() && PrecoValido();
    }

    public bool NomeNotNull() =>
        !string.IsNullOrWhiteSpace(_entity.Nome);

    public bool PrecoValido() =>
        _entity.Preco >= 0;
}
