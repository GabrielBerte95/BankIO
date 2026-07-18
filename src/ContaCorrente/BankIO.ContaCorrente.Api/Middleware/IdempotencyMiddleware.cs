using BankIO.BuildingBlocks.Idempotency;

namespace BankIO.ContaCorrente.Api.Middleware;

public sealed class IdempotencyMiddleware(RequestDelegate next)
{
    private const string HeaderName = "Idempotency-Key";

    public async Task InvokeAsync(HttpContext context, IIdempotencyStore store)
    {
        if (!EhEscrita(context.Request.Method)
            || !context.Request.Headers.TryGetValue(HeaderName, out var headerValue)
            || !Guid.TryParse(headerValue, out var chave))
        {
            await next(context);
            return;
        }

        var resultadoSalvo = await store.GetResultAsync(chave, context.RequestAborted);
        if (resultadoSalvo is not null)
        {
            context.Response.StatusCode = StatusCodes.Status200OK;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(resultadoSalvo, context.RequestAborted);
            return;
        }

        var corpoOriginal = context.Response.Body;
        using var buffer = new MemoryStream();
        context.Response.Body = buffer;

        await next(context);

        buffer.Position = 0;
        var corpo = await new StreamReader(buffer).ReadToEndAsync(context.RequestAborted);
        buffer.Position = 0;
        await buffer.CopyToAsync(corpoOriginal, context.RequestAborted);
        context.Response.Body = corpoOriginal;

        if (context.Response.StatusCode is >= 200 and < 300)
            await store.SaveAsync(chave, $"{context.Request.Method} {context.Request.Path}", corpo, context.RequestAborted);
    }

    private static bool EhEscrita(string metodo)
        => HttpMethods.IsPost(metodo) || HttpMethods.IsPatch(metodo) || HttpMethods.IsPut(metodo);
}
