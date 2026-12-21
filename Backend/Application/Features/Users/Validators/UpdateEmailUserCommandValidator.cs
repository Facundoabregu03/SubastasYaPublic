using Application.Features.Users.Commands;
using FluentValidation;


namespace Application.Features.Users.Validators
{
    public class UpdateEmailUserCommandValidator:AbstractValidator<UpdateEmailUserCommand>
    {
        public UpdateEmailUserCommandValidator()
        {
            RuleFor(u => u.UserId)
                .GreaterThan(0)
                .WithMessage("El ID del usuario debe ser mayor de cero");

            RuleFor(u => u.Email)
               .NotEmpty()
               .WithMessage("El campo Correo no puede estar vacio")
               .MaximumLength(100)
               .WithMessage("El campo Correo no puede superar los cien caracteres")
               .EmailAddress()
               .WithMessage("EL formato del Correo no es correcto");
        }
    }
}
