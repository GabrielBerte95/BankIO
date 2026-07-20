using FluentValidation;

namespace BankIO.Tarifas.Application.Tarifas.Registrar;

public sealed class RegistrarTarifaValidator : AbstractValidator<RegistrarTarifaCommand>
{
    public RegistrarTarifaValidator()
    {
        RuleFor(command => command.IdContaCorrente).NotEmpty();
    }
}
