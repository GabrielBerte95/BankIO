using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using Xunit;

namespace BankIO.Transferencia.Tests.Integration;

public class TransferenciaEndpointsTests(TransferenciaApiFactory factory) : IClassFixture<TransferenciaApiFactory>
{
    [Fact]
    public async Task Efetuar_CreditoFalha_InvocaEstornoNaOrigem()
    {
        var idContaOrigem = Guid.NewGuid();
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", factory.GerarToken(idContaOrigem));

        var resposta = await client.PostAsJsonAsync("/transferencias",
            new { idContaDestino = Guid.NewGuid(), senha = "senha123", valor = 50m });

        resposta.IsSuccessStatusCode.Should().BeFalse();
        factory.ContaCorrenteClient.CreditosChamados.Should().Contain(idContaOrigem);
    }

    [Fact]
    public async Task Efetuar_SemToken_RetornaNaoAutorizado()
    {
        var client = factory.CreateClient();

        var resposta = await client.PostAsJsonAsync("/transferencias",
            new { idContaDestino = Guid.NewGuid(), senha = "senha123", valor = 50m });

        resposta.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
