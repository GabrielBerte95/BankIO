using BankIO.BuildingBlocks.Messaging;

namespace BankIO.Tarifas.Application.Abstractions;

public interface IMessagePublisher
{
    Task PublishTarifacaoRealizadaAsync(TarifacaoRealizada evento, CancellationToken cancellationToken = default);
}
