using BankIO.BuildingBlocks.Messaging;
using BankIO.BuildingBlocks.Results;
using BankIO.Transferencia.Application.Abstractions;
using BankIO.Transferencia.Application.Transferencias.Efetuar;
using BankIO.Transferencia.Domain.Repositories;
using FluentAssertions;
using NSubstitute;
using Xunit;
using DomainTransferencia = BankIO.Transferencia.Domain.Entities.Transferencia;

namespace BankIO.Transferencia.Tests.Application;

public class EfetuarTransferenciaHandlerTests
{
    private readonly ITransferenciaRepository _transferencias = Substitute.For<ITransferenciaRepository>();
    private readonly IContaCorrenteClient _contaCorrente = Substitute.For<IContaCorrenteClient>();
    private readonly IMessagePublisher _publisher = Substitute.For<IMessagePublisher>();

    private EfetuarTransferenciaHandler CriarHandler() => new(_transferencias, _contaCorrente, _publisher);

    [Fact]
    public async Task Handle_DebitoFalha_RetornaErroSemCreditar()
    {
        _contaCorrente.DebitarAsync(Arg.Any<string>(), Arg.Any<decimal>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure(Error.InvalidAccount()));

        var command = new EfetuarTransferenciaCommand(Guid.NewGuid(), Guid.NewGuid(), "senha", 100m);
        var resultado = await CriarHandler().Handle(command, default);

        resultado.IsFailure.Should().BeTrue();
        await _contaCorrente.Received(0).CreditarAsync(Arg.Any<Guid>(), Arg.Any<decimal>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_CreditoFalha_EstornaOrigemERetornaErro()
    {
        var idContaOrigem = Guid.NewGuid();
        var idContaDestino = Guid.NewGuid();

        _contaCorrente.DebitarAsync(Arg.Any<string>(), Arg.Any<decimal>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success());
        _contaCorrente.CreditarAsync(idContaDestino, Arg.Any<decimal>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure(Error.InvalidAccount()));

        var command = new EfetuarTransferenciaCommand(idContaOrigem, idContaDestino, "senha", 100m);
        var resultado = await CriarHandler().Handle(command, default);

        resultado.IsFailure.Should().BeTrue();
        resultado.Error.Code.Should().Be("INVALID_ACCOUNT");
        await _contaCorrente.Received(1).CreditarAsync(idContaOrigem, 100m, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Sucesso_PersisteEPublicaEvento()
    {
        var idContaOrigem = Guid.NewGuid();
        var idContaDestino = Guid.NewGuid();

        _contaCorrente.DebitarAsync(Arg.Any<string>(), Arg.Any<decimal>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success());
        _contaCorrente.CreditarAsync(Arg.Any<Guid>(), Arg.Any<decimal>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success());

        var command = new EfetuarTransferenciaCommand(idContaOrigem, idContaDestino, "senha", 100m);
        var resultado = await CriarHandler().Handle(command, default);

        resultado.IsSuccess.Should().BeTrue();
        await _transferencias.Received(1).AdicionarAsync(Arg.Any<DomainTransferencia>(), Arg.Any<CancellationToken>());
        await _publisher.Received(1).PublishTransferenciaRealizadaAsync(
            Arg.Is<TransferenciaRealizada>(evento => evento.IdContaCorrente == idContaOrigem),
            Arg.Any<CancellationToken>());
    }
}
