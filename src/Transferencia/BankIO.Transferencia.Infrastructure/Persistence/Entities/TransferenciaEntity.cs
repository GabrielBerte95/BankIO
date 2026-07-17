namespace BankIO.Transferencia.Infrastructure.Persistence.Entities;

public class TransferenciaEntity
{
    public Guid Id { get; set; }
    public Guid IdContaCorrenteOrigem { get; set; }
    public Guid IdContaCorrenteDestino { get; set; }
    public DateTime DataMovimento { get; set; }
    public decimal Valor { get; set; }
}
