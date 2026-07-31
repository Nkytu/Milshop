using Milshop.Core.Dto.Usuario;
using Milshop.Db.Model;

namespace Milshop.Core.Converters;

public static class UsuarioConverter
{
    public static UsuarioDto ToDto(Usuario entity) => new(
        entity.Id,
        entity.Email ?? string.Empty,
        entity.NomeUsuario,
        entity.CPF,
        entity.DataNascimento,
        entity.Sexo,
        entity.Telefone,
        entity.CEP,
        entity.Rua,
        entity.NumeroResidencia,
        entity.Bairro,
        entity.Complemento);

    public static IEnumerable<UsuarioDto> ToDto(IEnumerable<Usuario> entities) =>
        entities.Select(ToDto);

    public static void ApplyUpdate(Usuario entity, UsuarioUpdateRequest request)
    {
        entity.NomeUsuario = request.NomeUsuario;
        entity.CPF = request.CPF;
        entity.DataNascimento = request.DataNascimento;
        entity.Sexo = request.Sexo;
        entity.Telefone = request.Telefone;
        entity.CEP = request.CEP;
        entity.Rua = request.Rua;
        entity.NumeroResidencia = request.NumeroResidencia;
        entity.Bairro = request.Bairro;
        entity.Complemento = request.Complemento;
    }
}
