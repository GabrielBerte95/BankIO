using BankIO.ContaCorrente.Domain.Entities;
using BankIO.ContaCorrente.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace BankIO.ContaCorrente.Tests.Domain;

public class MovimentoTests
{
    [Fact]
    public void Criar_ValorPositivo_RetornaSucesso()
    {
        var resultado = Movimento.Criar(Guid.NewGuid(), TipoMovimento.Credito, 50m);

        resultado.IsSuccess.Should().BeTrue();
        resultado.Value.Valor.Should().Be(50m);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Criar_ValorNaoPositivo_RetornaInvalidValue(decimal valor)
    {
        var resultado = Movimento.Criar(Guid.NewGuid(), TipoMovimento.Debito, valor);

        resultado.IsFailure.Should().BeTrue();
        resultado.Error.Code.Should().Be("INVALID_VALUE");
    }
}
