namespace BankIO.ContaCorrente.Api.Contracts;

public sealed record MovimentarContaRequest(int? NumeroContaDestino, string Senha, char TipoMovimento, decimal Valor);
