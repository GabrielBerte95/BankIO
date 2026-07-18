namespace BankIO.ContaCorrente.Api.Contracts;

public sealed record CadastrarContaRequest(string Cpf, string Nome, string Senha);
