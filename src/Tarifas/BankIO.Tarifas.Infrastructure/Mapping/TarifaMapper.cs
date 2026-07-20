using BankIO.Tarifas.Domain.Entities;
using BankIO.Tarifas.Infrastructure.Persistence.Entities;
using Riok.Mapperly.Abstractions;

namespace BankIO.Tarifas.Infrastructure.Mapping;

[Mapper]
public partial class TarifaMapper
{
    public partial TarifaEntity ToEntity(Tarifa tarifa);

    public Tarifa ToDomain(TarifaEntity entity)
        => Tarifa.Reconstituir(entity.Id, entity.IdContaCorrente, entity.Valor, entity.DataMovimento);
}
