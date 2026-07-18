using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using Xunit;

namespace BankIO.ContaCorrente.Tests.Integration;

public class ContaCorrenteEndpointsTests(ContaCorrenteApiFactory factory) : IClassFixture<ContaCorrenteApiFactory>
{
    [Fact]
    public async Task FluxoFeliz_CadastroLoginConsultaSaldo()
    {
        var client = factory.CreateClient();

        var cadastro = await client.PostAsJsonAsync("/contas",
            new { cpf = "52998224725", nome = "Fulano", senha = "senha123" });
        cadastro.EnsureSuccessStatusCode();
        var conta = await cadastro.Content.ReadFromJsonAsync<CadastroResponse>();

        var login = await client.PostAsJsonAsync("/login",
            new { numeroConta = conta!.Numero, senha = "senha123" });
        login.EnsureSuccessStatusCode();
        var autenticacao = await login.Content.ReadFromJsonAsync<LoginResponseDto>();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", autenticacao!.Token);

        var saldo = await client.GetAsync("/saldo");
        saldo.EnsureSuccessStatusCode();
        var corpo = await saldo.Content.ReadFromJsonAsync<SaldoResponseDto>();

        corpo!.Numero.Should().Be(conta.Numero);
        corpo.Saldo.Should().Be(0m);
    }

    [Fact]
    public async Task Saldo_SemToken_RetornaNaoAutorizado()
    {
        var client = factory.CreateClient();

        var resposta = await client.GetAsync("/saldo");

        resposta.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
    }

    private sealed record CadastroResponse(Guid Id, int Numero);
    private sealed record LoginResponseDto(string Token);
    private sealed record SaldoResponseDto(int Numero, string Titular, DateTime DataHoraConsulta, decimal Saldo);
}
