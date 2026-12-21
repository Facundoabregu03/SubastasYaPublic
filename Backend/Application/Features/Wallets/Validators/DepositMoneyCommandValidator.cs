using Application.Features.Wallets.Commands;
using FluentValidation;

namespace Application.Features.Wallets.Validators
{
    public class DepositMoneyCommandValidator : AbstractValidator<DepositMoneyCommand>
    {
        public DepositMoneyCommandValidator()
        {
            RuleFor(c => c.Amount).GreaterThan(0).WithMessage("El monto debe ser mayor a cero.");
        }
    }
}
