using BankIO.BuildingBlocks.Results;
using MediatR;

namespace BankIO.Transferencia.Application.Transferencias.Efetuar;

public sealed record EfetuarTransferenciaCommand(
    Guid IdContaOrigem,
    Guid IdContaDestino,
    string Senha,
    decimal Valor) : IRequest<Result>;
