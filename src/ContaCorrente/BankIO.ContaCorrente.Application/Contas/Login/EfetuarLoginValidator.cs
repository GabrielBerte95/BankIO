using FluentValidation;

namespace BankIO.ContaCorrente.Application.Contas.Login;

public sealed class EfetuarLoginValidator : AbstractValidator<EfetuarLoginCommand>
{
    public EfetuarLoginValidator()
    {
        RuleFor(command => command.NumeroConta).GreaterThan(0);
        RuleFor(command => command.Senha).NotEmpty();
    }
}
