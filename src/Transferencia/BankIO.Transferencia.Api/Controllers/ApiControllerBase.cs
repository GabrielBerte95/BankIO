using BankIO.BuildingBlocks.AspNetCore.Http;
using BankIO.BuildingBlocks.Results;
using Microsoft.AspNetCore.Mvc;

namespace BankIO.Transferencia.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult FromResult(Result result)
        => result.IsSuccess ? NoContent() : FromError(result.Error);

    protected IActionResult FromResult<T>(Result<T> result)
        => result.IsSuccess ? Ok(result.Value) : FromError(result.Error);

    protected IActionResult FromError(Error error)
        => StatusCode(error.Type.ToHttpStatusCode(), new { tipo = error.Code, mensagem = error.Message });
}
