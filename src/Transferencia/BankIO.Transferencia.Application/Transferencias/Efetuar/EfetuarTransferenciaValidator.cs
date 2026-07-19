using FluentValidation;

namespace BankIO.Transferencia.Application.Transferencias.Efetuar;

public sealed class EfetuarTransferenciaValidator : AbstractValidator<EfetuarTransferenciaCommand>
{
    public EfetuarTransferenciaValidator()
    {
        RuleFor(command => command.Senha).NotEmpty();
        RuleFor(command => command.IdContaDestino).NotEmpty();
    }
}
