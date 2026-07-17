using BankIO.BuildingBlocks.Results;

namespace BankIO.ContaCorrente.Domain.ValueObjects;

public sealed record Cpf
{
    public string Numero { get; }

    private Cpf(string numero) => Numero = numero;

    public static Result<Cpf> Criar(string? valor)
    {
        var digitos = new string((valor ?? string.Empty).Where(char.IsDigit).ToArray());

        return EhValido(digitos)
            ? new Cpf(digitos)
            : Result.Failure<Cpf>(Error.InvalidDocument());
    }

    private static bool EhValido(string cpf)
    {
        if (cpf.Length != 11 || cpf.Distinct().Count() == 1)
            return false;

        var numeros = cpf.Select(caractere => caractere - '0').ToArray();

        var soma1 = 0;
        for (var i = 0; i < 9; i++)
            soma1 += numeros[i] * (10 - i);

        var digito1 = soma1 % 11 < 2 ? 0 : 11 - soma1 % 11;
        if (numeros[9] != digito1)
            return false;

        var soma2 = 0;
        for (var i = 0; i < 10; i++)
            soma2 += numeros[i] * (11 - i);

        var digito2 = soma2 % 11 < 2 ? 0 : 11 - soma2 % 11;
        return numeros[10] == digito2;
    }
}
