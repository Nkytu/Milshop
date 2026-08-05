using Milshop.Db.Model;

namespace Milshop.Core.Biz;

public class AdicionarProdutoBiz
{
    private Produto _entity = null!;
    public List<string> errors { get; } = new();

    public bool IsValid(Produto entity)
    {
        _entity = entity;
        return NomeNotNull() && PrecoValido();
    }

    public bool NomeNotNull()
    {
        if (string.IsNullOrWhiteSpace(_entity.Nome)){
            errors.Add("Nome do produto não pode ser nulo ou vazio.");
            return false;
        }
        return true;
    }
        

    public bool PrecoValido(){
        
        if (_entity.Preco < 0){
            errors.Add("Preço do produto não pode ser negativo.");
            return false;
        }
        return true;
    }

    public List<string> GetErrors()
    {
        return errors;
    }   
}
