using FluentValidation;

namespace BankIO.ContaCorrente.Application.Contas.Movimentar;

public sealed class MovimentarContaValidator : AbstractValidator<MovimentarContaCommand>
{
    public MovimentarContaValidator()
    {
        RuleFor(command => command.Senha).NotEmpty();
    }
}
