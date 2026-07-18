using BankIO.ContaCorrente.Application.Abstractions;
using BankIO.ContaCorrente.Application.Contas.Inativar;
using BankIO.ContaCorrente.Domain.Repositories;
using BankIO.ContaCorrente.Domain.ValueObjects;
using FluentAssertions;
using NSubstitute;
using Xunit;
using Conta = BankIO.ContaCorrente.Domain.Entities.ContaCorrente;

namespace BankIO.ContaCorrente.Tests.Application;

public class InativarContaHandlerTests
{
    private readonly IContaCorrenteRepository _contas = Substitute.For<IContaCorrenteRepository>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();

    private InativarContaHandler CriarHandler() => new(_contas, _hasher);

    [Fact]
    public async Task Handle_ContaInexistente_RetornaInvalidAccount()
    {
        _contas.ObterPorIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Conta?)null);

        var resultado = await CriarHandler().Handle(new InativarContaCommand(Guid.NewGuid(), "senha"), default);

        resultado.Error.Code.Should().Be("INVALID_ACCOUNT");
    }

    [Fact]
    public async Task Handle_Valido_InativaEPersiste()
    {
        var id = Guid.NewGuid();
        var conta = Conta.Reconstituir(id, 1, "Fulano", Senha.FromHash("h", "s"), true);
        _contas.ObterPorIdAsync(id, Arg.Any<CancellationToken>()).Returns(conta);
        _hasher.Verify(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>()).Returns(true);

        var resultado = await CriarHandler().Handle(new InativarContaCommand(id, "senha"), default);

        resultado.IsSuccess.Should().BeTrue();
        conta.Ativo.Should().BeFalse();
        await _contas.Received(1).AtualizarAsync(conta, Arg.Any<CancellationToken>());
    }
}
