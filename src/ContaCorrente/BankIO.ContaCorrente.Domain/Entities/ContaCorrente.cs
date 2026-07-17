using BankIO.BuildingBlocks.Results;
using BankIO.ContaCorrente.Domain.Enums;
using BankIO.ContaCorrente.Domain.ValueObjects;

namespace BankIO.ContaCorrente.Domain.Entities;

public sealed class ContaCorrente
{
    public Guid Id { get; }
    public int Numero { get; }
    public string Nome { get; }
    public bool Ativo { get; private set; }
    public Senha Senha { get; }

    private ContaCorrente(Guid id, int numero, string nome, Senha senha, bool ativo)
    {
        Id = id;
        Numero = numero;
        Nome = nome;
        Senha = senha;
        Ativo = ativo;
    }

    public static ContaCorrente Criar(int numero, string nome, Senha senha)
        => new(Guid.NewGuid(), numero, nome, senha, ativo: true);

    public static ContaCorrente Reconstituir(Guid id, int numero, string nome, Senha senha, bool ativo)
        => new(id, numero, nome, senha, ativo);

    public void Inativar() => Ativo = false;

    public Result<Movimento> Movimentar(TipoMovimento tipo, decimal valor)
        => Ativo
            ? Movimento.Criar(Id, tipo, valor)
            : Result.Failure<Movimento>(Error.InactiveAccount());
}
