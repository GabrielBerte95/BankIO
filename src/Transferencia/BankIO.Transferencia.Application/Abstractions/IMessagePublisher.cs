using BankIO.BuildingBlocks.Messaging;

namespace BankIO.Transferencia.Application.Abstractions;

public interface IMessagePublisher
{
    Task PublishTransferenciaRealizadaAsync(TransferenciaRealizada evento, CancellationToken cancellationToken = default);
}
