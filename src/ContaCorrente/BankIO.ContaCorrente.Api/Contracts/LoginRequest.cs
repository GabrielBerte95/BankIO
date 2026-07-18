namespace BankIO.ContaCorrente.Api.Contracts;

public sealed record LoginRequest(int NumeroConta, string Senha);
