using BankIO.BuildingBlocks.Results;
using BankIO.ContaCorrente.Domain.Enums;

namespace BankIO.ContaCorrente.Domain.Entities;

public sealed class Movimento
{
    public Guid Id { get; }
    public Guid IdContaCorrente { get; }
    public DateTime DataMovimento { get; }
    public TipoMovimento Tipo { get; }
    public decimal Valor { get; }

    private Movimento(Guid id, Guid idContaCorrente, TipoMovimento tipo, decimal valor, DateTime dataMovimento)
    {
        Id = id;
        IdContaCorrente = idContaCorrente;
        Tipo = tipo;
        Valor = valor;
        DataMovimento = dataMovimento;
    }

    public static Result<Movimento> Criar(Guid idContaCorrente, TipoMovimento tipo, decimal valor)
        => valor <= 0
            ? Result.Failure<Movimento>(Error.InvalidValue())
            : new Movimento(Guid.NewGuid(), idContaCorrente, tipo, valor, DateTime.UtcNow);

    public static Movimento Reconstituir(Guid id, Guid idContaCorrente, TipoMovimento tipo, decimal valor, DateTime dataMovimento)
        => new(id, idContaCorrente, tipo, valor, dataMovimento);
}
