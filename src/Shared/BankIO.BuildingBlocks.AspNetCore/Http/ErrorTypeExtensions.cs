using BankIO.BuildingBlocks.Results;

namespace BankIO.BuildingBlocks.AspNetCore.Http;

public static class ErrorTypeExtensions
{
    public static int ToHttpStatusCode(this ErrorType type) => type switch
    {
        ErrorType.None => 200,
        ErrorType.InvalidDocument => 400,
        ErrorType.InvalidValue => 400,
        ErrorType.InvalidType => 400,
        ErrorType.InvalidAccount => 400,
        ErrorType.InactiveAccount => 400,
        ErrorType.UserUnauthorized => 401,
        ErrorType.NotFound => 404,
        ErrorType.Conflict => 409,
        _ => 500
    };
}
