namespace BankIO.ContaCorrente.Api.Contracts;

public sealed record CreditarContaRequest(Guid IdConta, decimal Valor);
