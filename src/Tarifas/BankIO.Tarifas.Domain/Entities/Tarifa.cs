using BankIO.BuildingBlocks.Results;

namespace BankIO.Tarifas.Domain.Entities;

public sealed class Tarifa
{
    public Guid Id { get; }
    public Guid IdContaCorrente { get; }
    public decimal Valor { get; }
    public DateTime DataMovimento { get; }

    private Tarifa(Guid id, Guid idContaCorrente, decimal valor, DateTime dataMovimento)
    {
        Id = id;
        IdContaCorrente = idContaCorrente;
        Valor = valor;
        DataMovimento = dataMovimento;
    }

    public static Result<Tarifa> Criar(Guid idContaCorrente, decimal valor)
    {
        if (valor <= 0)
            return Result.Failure<Tarifa>(Error.InvalidValue());

        return new Tarifa(Guid.NewGuid(), idContaCorrente, valor, DateTime.UtcNow);
    }

    public static Tarifa Reconstituir(Guid id, Guid idContaCorrente, decimal valor, DateTime dataMovimento)
        => new(id, idContaCorrente, valor, dataMovimento);
}
