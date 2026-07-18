namespace BankIO.ContaCorrente.Application.Abstractions;

public interface INumeroContaGenerator
{
    Task<int> GerarAsync(CancellationToken cancellationToken = default);
}
