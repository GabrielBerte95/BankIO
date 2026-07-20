using BankIO.BuildingBlocks.Messaging;
using BankIO.Tarifas.Application.Abstractions;
using BankIO.Tarifas.Application.Options;
using BankIO.Tarifas.Application.Tarifas.Registrar;
using BankIO.Tarifas.Domain.Entities;
using BankIO.Tarifas.Domain.Repositories;
using FluentAssertions;
using Microsoft.Extensions.Options;
using NSubstitute;
using Xunit;

namespace BankIO.Tarifas.Tests.Application;

public class RegistrarTarifaHandlerTests
{
    private readonly ITarifaRepository _tarifas = Substitute.For<ITarifaRepository>();
    private readonly IMessagePublisher _publisher = Substitute.For<IMessagePublisher>();
    private readonly IOptions<TarifaOptions> _options = Options.Create(new TarifaOptions { Valor = 2m });

    private RegistrarTarifaHandler CriarHandler() => new(_tarifas, _options, _publisher);

    [Fact]
    public async Task Handle_ContaValida_PersisteComValorConfigurado()
    {
        var idConta = Guid.NewGuid();

        var resultado = await CriarHandler().Handle(new RegistrarTarifaCommand(idConta), default);

        resultado.IsSuccess.Should().BeTrue();
        await _tarifas.Received(1).AdicionarAsync(
            Arg.Is<Tarifa>(tarifa => tarifa.IdContaCorrente == idConta && tarifa.Valor == 2m),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ContaValida_PublicaTarifacaoRealizada()
    {
        var idConta = Guid.NewGuid();

        await CriarHandler().Handle(new RegistrarTarifaCommand(idConta), default);

        await _publisher.Received(1).PublishTarifacaoRealizadaAsync(
            Arg.Is<TarifacaoRealizada>(evento => evento.IdConta == idConta && evento.Valor == 2m),
            Arg.Any<CancellationToken>());
    }
}
