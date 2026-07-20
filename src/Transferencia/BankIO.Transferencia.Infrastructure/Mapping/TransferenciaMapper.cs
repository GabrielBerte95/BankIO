using BankIO.Transferencia.Infrastructure.Persistence.Entities;
using Riok.Mapperly.Abstractions;
using Transferencia = BankIO.Transferencia.Domain.Entities.Transferencia;

namespace BankIO.Transferencia.Infrastructure.Mapping;

[Mapper]
public partial class TransferenciaMapper
{
    public partial TransferenciaEntity ToEntity(Transferencia transferencia);

    public Transferencia ToDomain(TransferenciaEntity entity)
        => Transferencia.Reconstituir(
            entity.Id,
            entity.IdContaCorrenteOrigem,
            entity.IdContaCorrenteDestino,
            entity.Valor,
            entity.DataMovimento);
}
