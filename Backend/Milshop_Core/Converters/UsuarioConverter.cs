using Milshop.Core.Dto;
using Milshop.Db.Model;

namespace Milshop.Core.Converters;

public static class UsuarioConverter
{
    public static UsuarioDto ToDto(Usuario entity) => new()
    {
        Id = entity.Id,
        Email = entity.Email ?? string.Empty,
        Nome = entity.Nome,
        CPF = entity.CPF,
        DataNascimento = entity.DataNascimento,
        Sexo = entity.Sexo,
        Telefone = entity.Telefone,
        CEP = entity.CEP,
        Rua = entity.Rua,
        NumeroResidencia = entity.NumeroResidencia,
        Bairro = entity.Bairro,
        Complemento = entity.Complemento
    };

    public static IEnumerable<UsuarioDto> ToDto(IEnumerable<Usuario> entities) =>
        entities.Select(ToDto);

    public static void ApplyUpdate(Usuario entity, CadastrarUsuarioDto dto)
    {
        entity.Nome = dto.Nome;
        entity.CPF = dto.CPF;
        entity.DataNascimento = dto.DataNascimento;
        entity.Sexo = dto.Sexo;
        entity.Telefone = dto.Telefone;
        entity.CEP = dto.CEP;
        entity.Rua = dto.Rua;
        entity.NumeroResidencia = dto.NumeroResidencia;
        entity.Bairro = dto.Bairro;
        entity.Complemento = dto.Complemento;
    }
}
