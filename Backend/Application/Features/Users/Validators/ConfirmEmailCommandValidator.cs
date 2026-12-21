using Application.Features.Users.Commands;
using FluentValidation;


namespace Application.Features.Users.Validators
{
    public class ConfirmEmailCommandValidator : AbstractValidator<ConfirmEmailCommand>
    {
        public ConfirmEmailCommandValidator()
        {
            RuleFor(x => x.Token)
                .NotEmpty()
                .WithMessage("El contenido del token no puede estar vacio");
        }
    }
}
