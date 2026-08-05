using Milshop.Db.Model;

namespace Milshop.Core.Biz;

public class CadastrarUsuarioBiz
{
    private Usuario _entity = null!;

    public bool IsValid(Usuario entity)
    {
        _entity = entity;
        return NomeNotNull() && EmailNotNull();
    }

    public bool NomeNotNull() =>
        !string.IsNullOrWhiteSpace(_entity.Nome);

    public bool EmailNotNull() =>
        !string.IsNullOrWhiteSpace(_entity.Email);
}
