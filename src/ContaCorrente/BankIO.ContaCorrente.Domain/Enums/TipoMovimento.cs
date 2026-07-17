using BankIO.BuildingBlocks.Results;

namespace BankIO.ContaCorrente.Domain.Enums;

public enum TipoMovimento
{
    Credito = 1,
    Debito = 2
}

public static class TipoMovimentoExtensions
{
    public static char ToCodigo(this TipoMovimento tipo)
        => tipo == TipoMovimento.Credito ? 'C' : 'D';

    public static Result<TipoMovimento> FromCodigo(char codigo)
        => char.ToUpperInvariant(codigo) switch
        {
            'C' => TipoMovimento.Credito,
            'D' => TipoMovimento.Debito,
            _ => Result.Failure<TipoMovimento>(Error.InvalidType())
        };
}
