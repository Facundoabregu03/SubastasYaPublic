using Application.Features.Users.Commands;
using FluentValidation;

namespace Application.Features.Users.Validators
{
    public class ResendConfirmationEmailCommandValidator : AbstractValidator<ResendConfirmationEmailCommand>
    {
        public ResendConfirmationEmailCommandValidator()
        {
            RuleFor(u => u.Identifier)
               .NotEmpty()
               .WithMessage("El campo no puede estar vacio")
               .MaximumLength(100)
               .WithMessage("El campo Correo no puede superar los cien caracteres");
        }
    }
}
