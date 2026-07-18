using FluentValidation;

namespace BankIO.ContaCorrente.Application.Contas.Cadastrar;

public sealed class CadastrarContaValidator : AbstractValidator<CadastrarContaCommand>
{
    public CadastrarContaValidator()
    {
        RuleFor(command => command.Cpf).NotEmpty();
        RuleFor(command => command.Nome).NotEmpty().MaximumLength(100);
        RuleFor(command => command.Senha).NotEmpty();
    }
}
