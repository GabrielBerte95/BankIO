using BankIO.ContaCorrente.Application.Abstractions;
using BankIO.ContaCorrente.Application.Contas.Movimentar;
using BankIO.ContaCorrente.Domain.Entities;
using BankIO.ContaCorrente.Domain.Repositories;
using BankIO.ContaCorrente.Domain.ValueObjects;
using FluentAssertions;
using NSubstitute;
using Xunit;
using Conta = BankIO.ContaCorrente.Domain.Entities.ContaCorrente;

namespace BankIO.ContaCorrente.Tests.Application;

public class MovimentarContaHandlerTests
{
    private readonly IContaCorrenteRepository _contas = Substitute.For<IContaCorrenteRepository>();
    private readonly IMovimentoRepository _movimentos = Substitute.For<IMovimentoRepository>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();

    private MovimentarContaHandler CriarHandler() => new(_contas, _movimentos, _hasher);

    private static Conta Conta123(Guid id) => Conta.Reconstituir(id, 123, "Fulano", Senha.FromHash("h", "s"), true);

    [Fact]
    public async Task Handle_ContaLogadaInexistente_RetornaInvalidAccount()
    {
        _contas.ObterPorIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Conta?)null);

        var resultado = await CriarHandler().Handle(
            new MovimentarContaCommand(Guid.NewGuid(), null, "senha", 'C', 10m), default);

        resultado.Error.Code.Should().Be("INVALID_ACCOUNT");
    }

    [Fact]
    public async Task Handle_SenhaInvalida_RetornaUnauthorized()
    {
        var id = Guid.NewGuid();
        _contas.ObterPorIdAsync(id, Arg.Any<CancellationToken>()).Returns(Conta123(id));
        _hasher.Verify(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>()).Returns(false);

        var resultado = await CriarHandler().Handle(
            new MovimentarContaCommand(id, null, "errada", 'C', 10m), default);

        resultado.Error.Code.Should().Be("USER_UNAUTHORIZED");
    }

    [Fact]
    public async Task Handle_DebitoEmContaDeTerceiro_RetornaInvalidType()
    {
        var idLogada = Guid.NewGuid();
        var logada = Conta.Reconstituir(idLogada, 123, "Fulano", Senha.FromHash("h", "s"), true);
        var terceiro = Conta.Reconstituir(Guid.NewGuid(), 999, "Outro", Senha.FromHash("h", "s"), true);
        _contas.ObterPorIdAsync(idLogada, Arg.Any<CancellationToken>()).Returns(logada);
        _contas.ObterPorNumeroAsync(999, Arg.Any<CancellationToken>()).Returns(terceiro);
        _hasher.Verify(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>()).Returns(true);

        var resultado = await CriarHandler().Handle(
            new MovimentarContaCommand(idLogada, 999, "senha", 'D', 10m), default);

        resultado.Error.Code.Should().Be("INVALID_TYPE");
    }

    [Fact]
    public async Task Handle_CreditoNaPropriaConta_RetornaSucesso()
    {
        var id = Guid.NewGuid();
        _contas.ObterPorIdAsync(id, Arg.Any<CancellationToken>()).Returns(Conta123(id));
        _hasher.Verify(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>()).Returns(true);

        var resultado = await CriarHandler().Handle(
            new MovimentarContaCommand(id, null, "senha", 'C', 50m), default);

        resultado.IsSuccess.Should().BeTrue();
        await _movimentos.Received(1).AdicionarAsync(Arg.Any<Movimento>(), Arg.Any<CancellationToken>());
    }
}
