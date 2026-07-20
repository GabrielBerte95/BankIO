namespace BankIO.Transferencia.Api.Contracts;

public sealed record EfetuarTransferenciaRequest(Guid IdContaDestino, string Senha, decimal Valor);
