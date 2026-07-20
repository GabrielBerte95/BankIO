using BankIO.Transferencia.Infrastructure.Persistence.Entities;
using Riok.Mapperly.Abstractions;

namespace BankIO.Transferencia.Infrastructure.Mapping;

[Mapper]
public partial class TransferenciaMapper
{
    public partial TransferenciaEntity ToEntity(Domain.Entities.Transferencia transferencia);

    public Domain.Entities.Transferencia ToDomain(TransferenciaEntity entity)
        => Domain.Entities.Transferencia.Reconstituir(
            entity.Id,
            entity.IdContaCorrenteOrigem,
            entity.IdContaCorrenteDestino,
            entity.Valor,
            entity.DataMovimento);
}
