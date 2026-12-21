using Application.Features.Users.Commands;
using FluentValidation;


namespace Application.Features.Users.Validators
{
    public class CreateUserCommandValidator: AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(u => u.Document)
                .NotEmpty()
                .WithMessage("El campo DNI no puede estar vacio")
                .Length(8,10)
                .WithMessage("El campo DNI no puede superar los diez digitos")
                .Matches(@"^\d+$")
                .WithMessage("El campo DNI solo acepta numeros");

            RuleFor(u => u.Name)
                .NotEmpty()
                .WithMessage("El campo Nombre no puede estar vacio")
                .MaximumLength(100)
                .WithMessage("El campo nombre no puede superar los cien caracteres");

            RuleFor(u=> u.LastName)
                .NotEmpty()
                .WithMessage("El campo Apellido no puede estar vacio")
                .MaximumLength(100)
                .WithMessage("El campo Apellido no puede superar los cien caracteres");

            RuleFor(u => u.Username)
                .NotEmpty()
                .WithMessage("El campo Username no puede estar vacio")
                .MaximumLength(100)
                .WithMessage("El campo Username no puede superar los cien caracteres")
                .MinimumLength(8)
                .WithMessage("El campo Username no puede tener menos de ocho digitos")
                .Matches($"[0-9]")
                .WithMessage("El Username debe tener al menos un numero");


            RuleFor(u => u.Email)
                .NotEmpty()
                .WithMessage("El campo Correo no puede estar vacio")
                .MaximumLength(100)
                .WithMessage("El campo Correo no puede superar los cien caracteres")
                .EmailAddress()
                .WithMessage("EL formato del Correo no es correcto");

            RuleFor(u => u.Password)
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
