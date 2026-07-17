using BankIO.ContaCorrente.Domain.Entities;
using BankIO.ContaCorrente.Domain.Enums;

namespace BankIO.ContaCorrente.Domain.Services;

public static class SaldoCalculator
{
    public static decimal Calcular(IEnumerable<Movimento> movimentos)
        => movimentos.Sum(movimento =>
            movimento.Tipo == TipoMovimento.Credito ? movimento.Valor : -movimento.Valor);
}
