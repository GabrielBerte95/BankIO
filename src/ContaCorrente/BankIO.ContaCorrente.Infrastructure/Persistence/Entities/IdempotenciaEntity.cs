namespace BankIO.ContaCorrente.Infrastructure.Persistence.Entities;

public class IdempotenciaEntity
{
    public Guid ChaveIdempotencia { get; set; }
    public string? Requisicao { get; set; }
    public string? Resultado { get; set; }
}
