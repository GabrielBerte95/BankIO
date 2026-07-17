namespace BankIO.Tarifas.Infrastructure.Persistence.Entities;

public class TarifaEntity
{
    public Guid Id { get; set; }
    public Guid IdContaCorrente { get; set; }
    public DateTime DataMovimento { get; set; }
    public decimal Valor { get; set; }
}
