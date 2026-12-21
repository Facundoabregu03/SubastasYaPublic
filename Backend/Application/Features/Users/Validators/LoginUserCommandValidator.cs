using Application.Features.Users.Commands;
using FluentValidation;


namespace Application.Features.Users.Validators
{
    public class LoginUserCommandValidator:AbstractValidator<LoginUserCommand>
    {
        public LoginUserCommandValidator()
        {
            RuleFor(u => u.Identifier)
                .NotEmpty()
                .WithMessage("El campo no puede estar vacio")
                .MaximumLength(100)
                .WithMessage("El campo Correo no puede superar los cien caracteres");


            RuleFor(u=>u.Password)
                .NotEmpty()
                .WithMessage("El campo Password no puede estar vacio")
                .MaximumLength(100)
                .WithMessage("El campo Password no puede superar los cien digitos")
                .MinimumLength(8)
                .WithMessage("El campo Password no puede tener menos de ocho digitos")
                .Matches($"[A-Z]")
                .WithMessage("La Password debe tener al menos una letra mayuscula")
                .Matches($"[a-z]")
                .WithMessage("La Password debe tener al menos una letra miniscula")
                .Matches($"[0-9]")
                .WithMessage("La Password debe tener al menos un numero");
        }
    }
}
