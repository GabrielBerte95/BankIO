using BankIO.ContaCorrente.Domain.Entities;
using BankIO.ContaCorrente.Domain.Enums;
using BankIO.ContaCorrente.Domain.Services;
using FluentAssertions;
using Xunit;

namespace BankIO.ContaCorrente.Tests.Domain;

public class SaldoCalculatorTests
{
    [Fact]
    public void Calcular_SemMovimentos_RetornaZero()
    {
        SaldoCalculator.Calcular([]).Should().Be(0m);
    }

    [Fact]
    public void Calcular_CreditosEDebitos_RetornaDiferenca()
    {
        var conta = Guid.NewGuid();
        var movimentos = new[]
        {
            Movimento.Criar(conta, TipoMovimento.Credito, 100m).Value,
            Movimento.Criar(conta, TipoMovimento.Debito, 30m).Value,
            Movimento.Criar(conta, TipoMovimento.Credito, 10m).Value
        };

        SaldoCalculator.Calcular(movimentos).Should().Be(80m);
    }
}
