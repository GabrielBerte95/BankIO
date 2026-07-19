using BankIO.BuildingBlocks.Results;

namespace BankIO.Transferencia.Domain.Entities;

public sealed class Transferencia
{
    public Guid Id { get; }
    public Guid IdContaCorrenteOrigem { get; }
    public Guid IdContaCorrenteDestino { get; }
    public DateTime DataMovimento { get; }
    public decimal Valor { get; }

    private Transferencia(Guid id, Guid idContaCorrenteOrigem, Guid idContaCorrenteDestino, decimal valor, DateTime dataMovimento)
    {
        Id = id;
        IdContaCorrenteOrigem = idContaCorrenteOrigem;
        IdContaCorrenteDestino = idContaCorrenteDestino;
        Valor = valor;
        DataMovimento = dataMovimento;
    }

    public static Result<Transferencia> Criar(Guid idContaCorrenteOrigem, Guid idContaCorrenteDestino, decimal valor)
    {
        if (valor <= 0)
            return Result.Failure<Transferencia>(Error.InvalidValue());

        if (idContaCorrenteOrigem == idContaCorrenteDestino)
            return Result.Failure<Transferencia>(Error.InvalidAccount("Conta de origem e destino não podem ser iguais."));

        return new Transferencia(Guid.NewGuid(), idContaCorrenteOrigem, idContaCorrenteDestino, valor, DateTime.UtcNow);
    }

    public static Transferencia Reconstituir(Guid id, Guid idContaCorrenteOrigem, Guid idContaCorrenteDestino, decimal valor, DateTime dataMovimento)
        => new(id, idContaCorrenteOrigem, idContaCorrenteDestino, valor, dataMovimento);
}
