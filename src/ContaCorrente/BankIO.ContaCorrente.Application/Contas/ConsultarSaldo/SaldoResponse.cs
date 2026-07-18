namespace BankIO.ContaCorrente.Application.Contas.ConsultarSaldo;

public sealed record SaldoResponse(int Numero, string Titular, DateTime DataHoraConsulta, decimal Saldo);
