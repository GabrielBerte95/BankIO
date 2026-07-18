using BankIO.BuildingBlocks.Results;
using MediatR;

namespace BankIO.ContaCorrente.Application.Contas.Movimentar;

public sealed record MovimentarContaCommand(
    Guid IdContaLogada,
    int? NumeroContaDestino,
    string Senha,
    char TipoMovimento,
    decimal Valor) : IRequest<Result>;
