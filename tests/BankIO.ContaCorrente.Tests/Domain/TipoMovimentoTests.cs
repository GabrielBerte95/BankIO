using BankIO.ContaCorrente.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace BankIO.ContaCorrente.Tests.Domain;

public class TipoMovimentoTests
{
    [Theory]
    [InlineData('C', TipoMovimento.Credito)]
    [InlineData('c', TipoMovimento.Credito)]
    [InlineData('D', TipoMovimento.Debito)]
    public void FromCodigo_Valido_RetornaTipo(char codigo, TipoMovimento esperado)
    {
        var resultado = TipoMovimentoExtensions.FromCodigo(codigo);

        resultado.IsSuccess.Should().BeTrue();
        resultado.Value.Should().Be(esperado);
    }

    [Fact]
    public void FromCodigo_Invalido_RetornaInvalidType()
    {
        var resultado = TipoMovimentoExtensions.FromCodigo('X');

        resultado.IsFailure.Should().BeTrue();
        resultado.Error.Code.Should().Be("INVALID_TYPE");
    }

    [Theory]
    [InlineData(TipoMovimento.Credito, 'C')]
    [InlineData(TipoMovimento.Debito, 'D')]
    public void ToCodigo_RetornaCaractere(TipoMovimento tipo, char esperado)
    {
        tipo.ToCodigo().Should().Be(esperado);
    }
}
