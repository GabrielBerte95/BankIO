using BankIO.ContaCorrente.Application.Abstractions;
using BankIO.ContaCorrente.Application.Contas.Login;
using BankIO.ContaCorrente.Domain.Repositories;
using BankIO.ContaCorrente.Domain.ValueObjects;
using FluentAssertions;
using NSubstitute;
using Xunit;
using Conta = BankIO.ContaCorrente.Domain.Entities.ContaCorrente;

namespace BankIO.ContaCorrente.Tests.Application;

public class EfetuarLoginHandlerTests
{
    private readonly IContaCorrenteRepository _contas = Substitute.For<IContaCorrenteRepository>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();

    private EfetuarLoginHandler CriarHandler() => new(_contas, _hasher);

    [Fact]
    public async Task Handle_ContaInexistente_RetornaUnauthorized()
    {
        _contas.ObterPorNumeroAsync(Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns((Conta?)null);

        var resultado = await CriarHandler().Handle(new EfetuarLoginCommand(1, "senha"), default);

        resultado.Error.Code.Should().Be("USER_UNAUTHORIZED");
    }

    [Fact]
    public async Task Handle_SenhaInvalida_RetornaUnauthorized()
    {
        var conta = Conta.Reconstituir(Guid.NewGuid(), 1, "Fulano", Senha.FromHash("h", "s"), true);
        _contas.ObterPorNumeroAsync(1, Arg.Any<CancellationToken>()).Returns(conta);
        _hasher.Verify(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>()).Returns(false);

        var resultado = await CriarHandler().Handle(new EfetuarLoginCommand(1, "errada"), default);

        resultado.Error.Code.Should().Be("USER_UNAUTHORIZED");
    }

    [Fact]
    public async Task Handle_CredenciaisValidas_RetornaIdConta()
    {
        var id = Guid.NewGuid();
        var conta = Conta.Reconstituir(id, 1, "Fulano", Senha.FromHash("h", "s"), true);
        _contas.ObterPorNumeroAsync(1, Arg.Any<CancellationToken>()).Returns(conta);
        _hasher.Verify(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>()).Returns(true);

        var resultado = await CriarHandler().Handle(new EfetuarLoginCommand(1, "senha"), default);

        resultado.IsSuccess.Should().BeTrue();
        resultado.Value.IdConta.Should().Be(id);
    }
}
