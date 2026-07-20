using BankIO.BuildingBlocks.Results;
using MediatR;

namespace BankIO.Tarifas.Application.Tarifas.Registrar;

public sealed record RegistrarTarifaCommand(Guid IdContaCorrente) : IRequest<Result>;
