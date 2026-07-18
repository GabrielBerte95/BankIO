using BankIO.ContaCorrente.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace BankIO.ContaCorrente.Tests.Domain;

public class CpfTests
{
    [Theory]
    [InlineData("52998224725")]
    [InlineData("111.444.777-35")]
    public void Criar_ComCpfValido_RetornaSucesso(string valor)
    {
        var resultado = Cpf.Criar(valor);

        resultado.IsSuccess.Should().BeTrue();
    }

    [Theory]
    [InlineData("11111111111")]
    [InlineData("12345678900")]
    [InlineData("123")]
    [InlineData(null)]
    public void Criar_ComCpfInvalido_RetornaInvalidDocument(string? valor)
    {
        var resultado = Cpf.Criar(valor);

        resultado.IsFailure.Should().BeTrue();
        resultado.Error.Code.Should().Be("INVALID_DOCUMENT");
    }
}
