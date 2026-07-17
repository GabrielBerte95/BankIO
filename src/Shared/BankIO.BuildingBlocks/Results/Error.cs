namespace BankIO.BuildingBlocks.Results;

public sealed record Error(ErrorType Type, string Code, string Message)
{
    public static readonly Error None = new(ErrorType.None, string.Empty, string.Empty);

    public static Error InvalidDocument(string message = "CPF inválido.")
        => new(ErrorType.InvalidDocument, "INVALID_DOCUMENT", message);

    public static Error UserUnauthorized(string message = "Usuário não autorizado.")
        => new(ErrorType.UserUnauthorized, "USER_UNAUTHORIZED", message);

    public static Error InvalidAccount(string message = "Conta inválida.")
        => new(ErrorType.InvalidAccount, "INVALID_ACCOUNT", message);

    public static Error InactiveAccount(string message = "Conta inativa.")
        => new(ErrorType.InactiveAccount, "INACTIVE_ACCOUNT", message);

    public static Error InvalidValue(string message = "Valor inválido.")
        => new(ErrorType.InvalidValue, "INVALID_VALUE", message);

    public static Error InvalidType(string message = "Tipo de movimento inválido.")
        => new(ErrorType.InvalidType, "INVALID_TYPE", message);
}
