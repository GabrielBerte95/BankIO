namespace BankIO.ContaCorrente.Application.Abstractions;

public interface IPasswordHasher
{
    (string Hash, string Salt) Hash(string senha);

    bool Verify(string senha, string hash, string salt);
}
