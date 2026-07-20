using FluentAssertions;
using Xunit;
using DomainTransferencia = BankIO.Transferencia.Domain.Entities.Transferencia;

namespace BankIO.Transferencia.Tests.Domain;

public class TransferenciaTests
{
    [Fact]
    public void Criar_DadosValidos_RetornaSucesso()
    {
        var resultado = DomainTransferencia.Criar(Guid.NewGuid(), Guid.NewGuid(), 100m);

        resultado.IsSuccess.Should().BeTrue();
        resultado.Value.Valor.Should().Be(100m);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Criar_ValorNaoPositivo_RetornaInvalidValue(decimal valor)
    {
        var resultado = DomainTransferencia.Criar(Guid.NewGuid(), Guid.NewGuid(), valor);

        resultado.IsFailure.Should().BeTrue();
        resultado.Error.Code.Should().Be("INVALID_VALUE");
    }

    [Fact]
    public void Criar_OrigemIgualDestino_RetornaInvalidAccount()
    {
        var idConta = Guid.NewGuid();

        var resultado = DomainTransferencia.Criar(idConta, idConta, 100m);

        resultado.IsFailure.Should().BeTrue();
        resultado.Error.Code.Should().Be("INVALID_ACCOUNT");
    }
}
