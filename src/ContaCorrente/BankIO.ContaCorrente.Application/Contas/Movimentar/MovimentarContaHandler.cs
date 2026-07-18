using BankIO.BuildingBlocks.Results;
using BankIO.ContaCorrente.Application.Abstractions;
using BankIO.ContaCorrente.Domain.Enums;
using BankIO.ContaCorrente.Domain.Repositories;
using MediatR;
using Conta = BankIO.ContaCorrente.Domain.Entities.ContaCorrente;

namespace BankIO.ContaCorrente.Application.Contas.Movimentar;

public sealed class MovimentarContaHandler(
    IContaCorrenteRepository contas,
    IMovimentoRepository movimentos,
    IPasswordHasher passwordHasher)
    : IRequestHandler<MovimentarContaCommand, Result>
{
    public async Task<Result> Handle(MovimentarContaCommand request, CancellationToken cancellationToken)
    {
        var contaLogada = await contas.ObterPorIdAsync(request.IdContaLogada, cancellationToken);
        if (contaLogada is null)
            return Result.Failure(Error.InvalidAccount());

        if (!passwordHasher.Verify(request.Senha, contaLogada.Senha.Hash, contaLogada.Senha.Salt))
            return Result.Failure(Error.UserUnauthorized());

        var tipo = TipoMovimentoExtensions.FromCodigo(request.TipoMovimento);
        if (tipo.IsFailure)
            return Result.Failure(tipo.Error);

        Conta contaDestino = contaLogada;
        if (request.NumeroContaDestino is int numero && numero != contaLogada.Numero)
        {
            var destino = await contas.ObterPorNumeroAsync(numero, cancellationToken);
            if (destino is null)
                return Result.Failure(Error.InvalidAccount());

            contaDestino = destino;
        }

        if (tipo.Value == TipoMovimento.Debito && contaDestino.Id != contaLogada.Id)
            return Result.Failure(Error.InvalidType("Débito só é permitido na própria conta."));

        var movimento = contaDestino.Movimentar(tipo.Value, request.Valor);
        if (movimento.IsFailure)
            return Result.Failure(movimento.Error);

        await movimentos.AdicionarAsync(movimento.Value, cancellationToken);

        return Result.Success();
    }
}
