using BankIO.ContaCorrente.Application.Contas.DebitarTarifa;
using BankIO.ContaCorrente.Domain.Entities;
using BankIO.ContaCorrente.Domain.Repositories;
using BankIO.ContaCorrente.Domain.ValueObjects;
using FluentAssertions;
using NSubstitute;
using Xunit;
using Conta = BankIO.ContaCorrente.Domain.Entities.ContaCorrente;

namespace BankIO.ContaCorrente.Tests.Application;

public class DebitarTarifaHandlerTests
{
    private readonly IContaCorrenteRepository _contas = Substitute.For<IContaCorrenteRepository>();
    private readonly IMovimentoRepository _movimentos = Substitute.For<IMovimentoRepository>();

    private DebitarTarifaHandler CriarHandler() => new(_contas, _movimentos);

    [Fact]
    public async Task Handle_ContaInexistente_RetornaInvalidAccount()
    {
        _contas.ObterPorIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Conta?)null);

        var resultado = await CriarHandler().Handle(new DebitarTarifaCommand(Guid.NewGuid(), 2m), default);

        resultado.Error.Code.Should().Be("INVALID_ACCOUNT");
    }

    [Fact]
    public async Task Handle_ContaAtiva_DebitaComSucesso()
    {
        var id = Guid.NewGuid();
        _contas.ObterPorIdAsync(id, Arg.Any<CancellationToken>())
            .Returns(Conta.Reconstituir(id, 1, "Fulano", Senha.FromHash("h", "s"), true));

        var resultado = await CriarHandler().Handle(new DebitarTarifaCommand(id, 2m), default);

        resultado.IsSuccess.Should().BeTrue();
        await _movimentos.Received(1).AdicionarAsync(Arg.Any<Movimento>(), Arg.Any<CancellationToken>());
    }
}
