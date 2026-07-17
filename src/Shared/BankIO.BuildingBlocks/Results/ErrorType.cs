namespace BankIO.BuildingBlocks.Results;

public enum ErrorType
{
    None = 0,
    InvalidDocument,
    UserUnauthorized,
    InvalidAccount,
    InactiveAccount,
    InvalidValue,
    InvalidType,
    Conflict,
    NotFound,
    Unexpected
}
