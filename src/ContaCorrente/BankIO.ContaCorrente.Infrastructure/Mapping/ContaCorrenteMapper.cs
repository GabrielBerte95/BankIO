using BankIO.ContaCorrente.Domain.Enums;
using BankIO.ContaCorrente.Domain.ValueObjects;
using BankIO.ContaCorrente.Infrastructure.Persistence.Entities;
using Riok.Mapperly.Abstractions;

namespace BankIO.ContaCorrente.Infrastructure.Mapping;

[Mapper]
public partial class ContaCorrenteMapper
{
    [MapperIgnoreTarget(nameof(ContaCorrenteEntity.Movimentos))]
    [MapProperty("Senha.Hash", nameof(ContaCorrenteEntity.Senha))]
    [MapProperty("Senha.Salt", nameof(ContaCorrenteEntity.Salt))]
    public partial ContaCorrenteEntity ToEntity(Domain.Entities.ContaCorrente conta);

    [MapperIgnoreTarget(nameof(MovimentoEntity.ContaCorrente))]
    [MapProperty(nameof(Domain.Entities.Movimento.Tipo), nameof(MovimentoEntity.TipoMovimento))]
    public partial MovimentoEntity ToEntity(Domain.Entities.Movimento movimento);

    public Domain.Entities.ContaCorrente ToDomain(ContaCorrenteEntity entity)
        => Domain.Entities.ContaCorrente.Reconstituir(
            entity.Id,
            entity.Numero,
            entity.Nome,
            Senha.FromHash(entity.Senha, entity.Salt),
            entity.Ativo);

    public Domain.Entities.Movimento ToDomain(MovimentoEntity entity)
        => Domain.Entities.Movimento.Reconstituir(
            entity.Id,
            entity.IdContaCorrente,
            TipoMovimentoExtensions.FromCodigo(entity.TipoMovimento).Value,
            entity.Valor,
            entity.DataMovimento);

    private static char MapTipoMovimento(TipoMovimento tipo) => tipo.ToCodigo();
}
