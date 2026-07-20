using FluentValidation;

namespace BankIO.Transferencia.Api.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException exception)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new
            {
                tipo = "VALIDATION_ERROR",
                mensagens = exception.Errors.Select(erro => erro.ErrorMessage)
            });
        }
        catch (Exception)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new
            {
                tipo = "UNEXPECTED",
                mensagem = "Ocorreu um erro inesperado."
            });
        }
    }
}
