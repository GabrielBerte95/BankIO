using BankIO.ContaCorrente.Application.Contas.ConsultarSaldo;
using BankIO.ContaCorrente.Domain.Entities;
using BankIO.ContaCorrente.Domain.Enums;
using BankIO.ContaCorrente.Domain.Repositories;
using BankIO.ContaCorrente.Domain.ValueObjects;
using FluentAssertions;
using NSubstitute;
using Xunit;
using Conta = BankIO.ContaCorrente.Domain.Entities.ContaCorrente;

namespace BankIO.ContaCorrente.Tests.Application;

public class ConsultarSaldoHandlerTests
{
    private readonly IContaCorrenteRepository _contas = Substitute.For<IContaCorrenteRepository>();
    private readonly IMovimentoRepository _movimentos = Substitute.For<IMovimentoRepository>();

    private ConsultarSaldoHandler CriarHandler() => new(_contas, _movimentos);

    [Fact]
    public async Task Handle_ContaInexistente_RetornaInvalidAccount()
    {
        _contas.ObterPorIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Conta?)null);

        var resultado = await CriarHandler().Handle(new ConsultarSaldoQuery(Guid.NewGuid()), default);

        resultado.Error.Code.Should().Be("INVALID_ACCOUNT");
    }

    [Fact]
    public async Task Handle_ContaInativa_RetornaInactiveAccount()
    {
        var id = Guid.NewGuid();
        _contas.ObterPorIdAsync(id, Arg.Any<CancellationToken>())
            .Returns(Conta.Reconstituir(id, 1, "Fulano", Senha.FromHash("h", "s"), false));

        var resultado = await CriarHandler().Handle(new ConsultarSaldoQuery(id), default);

        resultado.Error.Code.Should().Be("INACTIVE_ACCOUNT");
    }

    [Fact]
    public async Task Handle_ContaAtiva_RetornaSaldo()
    {
        var id = Guid.NewGuid();
        _contas.ObterPorIdAsync(id, Arg.Any<CancellationToken>())
            .Returns(Conta.Reconstituir(id, 55, "Fulano", Senha.FromHash("h", "s"), true));
        _movimentos.ObterPorContaAsync(id, Arg.Any<CancellationToken>()).Returns(new[]
        {
            Movimento.Criar(id, TipoMovimento.Credito, 100m).Value,
            Movimento.Criar(id, TipoMovimento.Debito, 40m).Value
        });

        var resultado = await CriarHandler().Handle(new ConsultarSaldoQuery(id), default);

        resultado.IsSuccess.Should().BeTrue();
        resultado.Value.Numero.Should().Be(55);
        resultado.Value.Saldo.Should().Be(60m);
    }
}
