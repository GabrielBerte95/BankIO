using BankIO.BuildingBlocks.Messaging;
using BankIO.BuildingBlocks.Results;
using BankIO.Tarifas.Application.Abstractions;
using BankIO.Tarifas.Application.Options;
using BankIO.Tarifas.Domain.Entities;
using BankIO.Tarifas.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace BankIO.Tarifas.Application.Tarifas.Registrar;

public sealed class RegistrarTarifaHandler(
    ITarifaRepository tarifas,
    IOptions<TarifaOptions> options,
    IMessagePublisher publisher)
    : IRequestHandler<RegistrarTarifaCommand, Result>
{
    public async Task<Result> Handle(RegistrarTarifaCommand request, CancellationToken cancellationToken)
    {
        var tarifa = Tarifa.Criar(request.IdContaCorrente, options.Value.Valor);
        if (tarifa.IsFailure)
            return Result.Failure(tarifa.Error);

        await tarifas.AdicionarAsync(tarifa.Value, cancellationToken);

        await publisher.PublishTarifacaoRealizadaAsync(
            new TarifacaoRealizada(request.IdContaCorrente, options.Value.Valor),
            cancellationToken);

        return Result.Success();
    }
}
