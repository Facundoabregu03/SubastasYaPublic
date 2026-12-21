using Application.Features.Categories.Commands;
using FluentValidation;


namespace Application.Features.Bids.Validators
{
    public class AddCategoryCommandValidator : AbstractValidator<AddCategoryCommand>
    {
        public AddCategoryCommandValidator() {
            RuleFor(c => c.Name)
                .MaximumLength(100)
                .WithMessage("El nombre de la categoria no puede superar los 100 caracteres.")
                    .Must(nombre => !string.IsNullOrWhiteSpace(nombre))
                    .WithMessage("El nombre ingresado no debe esta vacio")
                      .Matches(@"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ ]+$")
                      .WithMessage("Nombre no puede contener caracteres especiales.");
            RuleFor(c => c.IconUrl)
                .NotEmpty()
                .WithMessage("La categoria debe contener la fuente del icono que la representa.");
        }
    }
}
