namespace BankIO.ContaCorrente.Infrastructure.Persistence.Entities;

public class ContaCorrenteEntity
{
    public Guid Id { get; set; }
    public int Numero { get; set; }
    public string Nome { get; set; } = string.Empty;
    public bool Ativo { get; set; }
    public string Senha { get; set; } = string.Empty;
    public string Salt { get; set; } = string.Empty;
    public ICollection<MovimentoEntity> Movimentos { get; set; } = new List<MovimentoEntity>();
}
