using BankIO.Tarifas.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace BankIO.Tarifas.Tests.Domain;

public class TarifaTests
{
    [Fact]
    public void Criar_ValorPositivo_RetornaSucesso()
    {
        var resultado = Tarifa.Criar(Guid.NewGuid(), 2m);

        resultado.IsSuccess.Should().BeTrue();
        resultado.Value.Valor.Should().Be(2m);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Criar_ValorNaoPositivo_RetornaInvalidValue(decimal valor)
    {
        var resultado = Tarifa.Criar(Guid.NewGuid(), valor);

        resultado.IsFailure.Should().BeTrue();
        resultado.Error.Code.Should().Be("INVALID_VALUE");
    }
}
