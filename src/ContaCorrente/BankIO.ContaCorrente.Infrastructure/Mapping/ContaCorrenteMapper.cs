using BankIO.ContaCorrente.Domain.Enums;
using BankIO.ContaCorrente.Domain.ValueObjects;
using BankIO.ContaCorrente.Infrastructure.Persistence.Entities;
using Riok.Mapperly.Abstractions;
using Conta = BankIO.ContaCorrente.Domain.Entities.ContaCorrente;
using Movimento = BankIO.ContaCorrente.Domain.Entities.Movimento;

namespace BankIO.ContaCorrente.Infrastructure.Mapping;

[Mapper]
public partial class ContaCorrenteMapper
{
    [MapperIgnoreTarget(nameof(ContaCorrenteEntity.Movimentos))]
    [MapProperty("Senha.Hash", nameof(ContaCorrenteEntity.Senha))]
    [MapProperty("Senha.Salt", nameof(ContaCorrenteEntity.Salt))]
    public partial ContaCorrenteEntity ToEntity(Conta conta);

    [MapperIgnoreTarget(nameof(MovimentoEntity.ContaCorrente))]
    [MapProperty(nameof(Movimento.Tipo), nameof(MovimentoEntity.TipoMovimento))]
    public partial MovimentoEntity ToEntity(Movimento movimento);

    public Conta ToDomain(ContaCorrenteEntity entity)
        => Conta.Reconstituir(
            entity.Id,
            entity.Numero,
            entity.Nome,
            Senha.FromHash(entity.Senha, entity.Salt),
            entity.Ativo);

    public Movimento ToDomain(MovimentoEntity entity)
        => Movimento.Reconstituir(
            entity.Id,
            entity.IdContaCorrente,
            TipoMovimentoExtensions.FromCodigo(entity.TipoMovimento).Value,
            entity.Valor,
            entity.DataMovimento);

    private static char MapTipoMovimento(TipoMovimento tipo) => tipo.ToCodigo();
}
