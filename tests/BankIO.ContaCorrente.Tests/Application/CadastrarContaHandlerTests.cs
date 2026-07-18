using BankIO.ContaCorrente.Application.Abstractions;
using BankIO.ContaCorrente.Application.Contas.Cadastrar;
using BankIO.ContaCorrente.Domain.Repositories;
using FluentAssertions;
using NSubstitute;
using Xunit;
using Conta = BankIO.ContaCorrente.Domain.Entities.ContaCorrente;

namespace BankIO.ContaCorrente.Tests.Application;

public class CadastrarContaHandlerTests
{
    private readonly IContaCorrenteRepository _contas = Substitute.For<IContaCorrenteRepository>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();
    private readonly INumeroContaGenerator _numeros = Substitute.For<INumeroContaGenerator>();

    private CadastrarContaHandler CriarHandler() => new(_contas, _hasher, _numeros);

    [Fact]
    public async Task Handle_CpfInvalido_RetornaInvalidDocument()
    {
        var resultado = await CriarHandler().Handle(new CadastrarContaCommand("123", "Fulano", "senha"), default);

        resultado.IsFailure.Should().BeTrue();
        resultado.Error.Code.Should().Be("INVALID_DOCUMENT");
    }

    [Fact]
    public async Task Handle_CpfValido_PersisteERetornaNumero()
    {
        _hasher.Hash(Arg.Any<string>()).Returns(("hash", "salt"));
        _numeros.GerarAsync(Arg.Any<CancellationToken>()).Returns(987);

        var resultado = await CriarHandler().Handle(new CadastrarContaCommand("52998224725", "Fulano", "senha"), default);

        resultado.IsSuccess.Should().BeTrue();
        resultado.Value.Numero.Should().Be(987);
        await _contas.Received(1).AdicionarAsync(Arg.Any<Conta>(), Arg.Any<CancellationToken>());
    }
}
