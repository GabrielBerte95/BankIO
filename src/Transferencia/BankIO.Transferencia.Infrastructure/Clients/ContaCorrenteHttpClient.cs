using System.Net.Http.Json;
using System.Text.Json;
using BankIO.BuildingBlocks.Results;
using BankIO.Transferencia.Application.Abstractions;
using Microsoft.AspNetCore.Http;

namespace BankIO.Transferencia.Infrastructure.Clients;

public sealed class ContaCorrenteHttpClient(HttpClient httpClient, IHttpContextAccessor httpContextAccessor) : IContaCorrenteClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public Task<Result> DebitarAsync(string senha, decimal valor, CancellationToken cancellationToken = default)
        => EnviarAsync("movimentacoes", new MovimentarContaRequestDto(null, senha, 'D', valor), cancellationToken);

    public Task<Result> CreditarAsync(Guid idConta, decimal valor, CancellationToken cancellationToken = default)
        => EnviarAsync("movimentacoes/credito", new CreditarContaRequestDto(idConta, valor), cancellationToken);

    private async Task<Result> EnviarAsync<TRequest>(string caminho, TRequest request, CancellationToken cancellationToken)
    {
        PropagarToken();

        var response = await httpClient.PostAsJsonAsync(caminho, request, JsonOptions, cancellationToken);

        if (response.IsSuccessStatusCode)
            return Result.Success();

        var erro = await response.Content.ReadFromJsonAsync<ErrorResponseDto>(JsonOptions, cancellationToken);
        return Result.Failure(MapearErro(erro));
    }

    private void PropagarToken()
    {
        var authorization = httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();
        if (string.IsNullOrEmpty(authorization))
            return;

        httpClient.DefaultRequestHeaders.Remove("Authorization");
        httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", authorization);
    }

    private static Error MapearErro(ErrorResponseDto? erro)
    {
        if (erro is null)
            return Error.InvalidAccount();

        return erro.Tipo switch
        {
            "INVALID_DOCUMENT" => Error.InvalidDocument(erro.Mensagem),
            "USER_UNAUTHORIZED" => Error.UserUnauthorized(erro.Mensagem),
            "INVALID_ACCOUNT" => Error.InvalidAccount(erro.Mensagem),
            "INACTIVE_ACCOUNT" => Error.InactiveAccount(erro.Mensagem),
            "INVALID_VALUE" => Error.InvalidValue(erro.Mensagem),
            "INVALID_TYPE" => Error.InvalidType(erro.Mensagem),
            _ => Error.InvalidAccount(erro.Mensagem)
        };
    }

    private sealed record MovimentarContaRequestDto(int? NumeroContaDestino, string Senha, char TipoMovimento, decimal Valor);

    private sealed record CreditarContaRequestDto(Guid IdConta, decimal Valor);

    private sealed record ErrorResponseDto(string Tipo, string Mensagem);
}
