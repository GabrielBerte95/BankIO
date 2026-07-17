namespace BankIO.ContaCorrente.Domain.ValueObjects;

public sealed record Senha
{
    public string Hash { get; }
    public string Salt { get; }

    private Senha(string hash, string salt)
    {
        Hash = hash;
        Salt = salt;
    }

    public static Senha FromHash(string hash, string salt) => new(hash, salt);
}
