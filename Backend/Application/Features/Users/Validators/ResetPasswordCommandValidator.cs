using Application.Features.Users.Commands;
using FluentValidation;
using System.Linq;

namespace Application.Features.Users.Validators
{
    public class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
    {
        public ResetPasswordCommandValidator() 
        {
            RuleFor(x => x.Token)
              .NotEmpty()
              .WithMessage("El contenido del token no puede estar vacio");
            RuleFor(u => u.NewPassword)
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
