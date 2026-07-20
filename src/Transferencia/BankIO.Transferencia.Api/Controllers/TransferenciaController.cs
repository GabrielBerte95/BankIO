using BankIO.BuildingBlocks.AspNetCore.Authentication;
using BankIO.Transferencia.Api.Contracts;
using BankIO.Transferencia.Application.Transferencias.Efetuar;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankIO.Transferencia.Api.Controllers;

[Authorize]
public sealed class TransferenciaController(IMediator mediator) : ApiControllerBase
{
    [HttpPost("transferencias")]
    public async Task<IActionResult> Efetuar(EfetuarTransferenciaRequest request, CancellationToken cancellationToken)
    {
        var idContaOrigem = User.GetAccountId();
        if (idContaOrigem is null)
            return Unauthorized();

        var result = await mediator.Send(
            new EfetuarTransferenciaCommand(idContaOrigem.Value, request.IdContaDestino, request.Senha, request.Valor),
            cancellationToken);

        return FromResult(result);
    }
}
