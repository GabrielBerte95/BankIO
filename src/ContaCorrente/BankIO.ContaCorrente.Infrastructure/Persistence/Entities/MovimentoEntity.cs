namespace BankIO.ContaCorrente.Infrastructure.Persistence.Entities;

public class MovimentoEntity
{
    public Guid Id { get; set; }
    public Guid IdContaCorrente { get; set; }
    public DateTime DataMovimento { get; set; }
    public char TipoMovimento { get; set; }
    public decimal Valor { get; set; }
    public ContaCorrenteEntity ContaCorrente { get; set; } = null!;
}
