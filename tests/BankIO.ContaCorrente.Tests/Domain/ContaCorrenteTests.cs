using BankIO.ContaCorrente.Domain.Enums;
using BankIO.ContaCorrente.Domain.ValueObjects;
using FluentAssertions;
using Xunit;
using Conta = BankIO.ContaCorrente.Domain.Entities.ContaCorrente;

namespace BankIO.ContaCorrente.Tests.Domain;

public class ContaCorrenteTests
{
    private static Conta NovaConta(bool ativa = true)
        => Conta.Reconstituir(Guid.NewGuid(), 123, "Fulano", Senha.FromHash("hash", "salt"), ativa);

    [Fact]
    public void Criar_NovaConta_FicaAtiva()
    {
        var conta = Conta.Criar(1, "Fulano", Senha.FromHash("h", "s"));

        conta.Ativo.Should().BeTrue();
    }

    [Fact]
    public void Inativar_TornaContaInativa()
    {
        var conta = NovaConta();

        conta.Inativar();

        conta.Ativo.Should().BeFalse();
    }

    [Fact]
    public void Movimentar_ContaInativa_RetornaInactiveAccount()
    {
        var conta = NovaConta(ativa: false);

        var resultado = conta.Movimentar(TipoMovimento.Credito, 10m);

        resultado.IsFailure.Should().BeTrue();
        resultado.Error.Code.Should().Be("INACTIVE_ACCOUNT");
    }

    [Fact]
    public void Movimentar_ValorInvalido_RetornaInvalidValue()
    {
        var conta = NovaConta();

        var resultado = conta.Movimentar(TipoMovimento.Debito, 0m);

        resultado.IsFailure.Should().BeTrue();
        resultado.Error.Code.Should().Be("INVALID_VALUE");
    }

    [Fact]
    public void Movimentar_CreditoValido_RetornaMovimento()
    {
        var conta = NovaConta();

        var resultado = conta.Movimentar(TipoMovimento.Credito, 100m);

        resultado.IsSuccess.Should().BeTrue();
        resultado.Value.Tipo.Should().Be(TipoMovimento.Credito);
    }
}
