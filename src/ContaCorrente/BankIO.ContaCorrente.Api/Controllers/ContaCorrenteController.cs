using BankIO.BuildingBlocks.AspNetCore.Authentication;
using BankIO.ContaCorrente.Api.Contracts;
using BankIO.ContaCorrente.Application.Contas.Cadastrar;
using BankIO.ContaCorrente.Application.Contas.ConsultarSaldo;
using BankIO.ContaCorrente.Application.Contas.Creditar;
using BankIO.ContaCorrente.Application.Contas.Inativar;
using BankIO.ContaCorrente.Application.Contas.Login;
using BankIO.ContaCorrente.Application.Contas.Movimentar;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankIO.ContaCorrente.Api.Controllers;

[Authorize]
public sealed class ContaCorrenteController(IMediator mediator, IJwtTokenGenerator tokenGenerator) : ApiControllerBase
{
    [HttpPost("cadastrar-contas")]
    [AllowAnonymous]
    public async Task<IActionResult> Cadastrar(CadastrarContaRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new CadastrarContaCommand(request.Cpf, request.Nome, request.Senha), cancellationToken);

        return FromResult(result);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new EfetuarLoginCommand(request.NumeroConta, request.Senha), cancellationToken);

        if (result.IsFailure)
            return FromError(result.Error);

        var token = tokenGenerator.GenerateToken(result.Value.IdConta);
        return Ok(new { token });
    }

    [HttpPatch("contas/inativar")]
    public async Task<IActionResult> Inativar(InativarContaRequest request, CancellationToken cancellationToken)
    {
        var idConta = User.GetAccountId();
        if (idConta is null)
            return Unauthorized();

        var result = await mediator.Send(
            new InativarContaCommand(idConta.Value, request.Senha), cancellationToken);

        return FromResult(result);
    }

    [HttpPost("movimentacoes")]
    public async Task<IActionResult> Movimentar(MovimentarContaRequest request, CancellationToken cancellationToken)
    {
        var idConta = User.GetAccountId();
        if (idConta is null)
            return Unauthorized();

        var result = await mediator.Send(
            new MovimentarContaCommand(idConta.Value, request.NumeroContaDestino, request.Senha, request.TipoMovimento, request.Valor),
            cancellationToken);

        return FromResult(result);
    }

    [HttpPost("movimentacoes/credito")]
    public async Task<IActionResult> Creditar(CreditarContaRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new CreditarContaCommand(request.IdConta, request.Valor), cancellationToken);

        return FromResult(result);
    }

    [HttpGet("saldo")]
    public async Task<IActionResult> ConsultarSaldo(CancellationToken cancellationToken)
    {
        var idConta = User.GetAccountId();
        if (idConta is null)
            return Unauthorized();

        var result = await mediator.Send(new ConsultarSaldoQuery(idConta.Value), cancellationToken);

        return FromResult(result);
    }
}
