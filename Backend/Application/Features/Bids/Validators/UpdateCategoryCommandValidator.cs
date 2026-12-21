using Application.Features.Categories.Commands;
using FluentValidation;


namespace Application.Features.Bids.Validators
{
    public class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
    {
        public UpdateCategoryCommandValidator() {
            RuleFor(c => c.Id).GreaterThan(0).WithMessage("El id debe ser mayor a cero");

            RuleFor(c=>c.Name)
                .MaximumLength(100)
                .WithMessage("El nombre de la categoria no puede superar los 100 caracteres")
                    .Must(nombre=> !string.IsNullOrWhiteSpace(nombre))
                    .WithMessage("El nombre ingresado no debe esta vacio")
                      .Matches(@"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ ]+$")
                      .WithMessage("Nombre no puede contener caracteres especiales")
                      .When(c=> c.Name!=null);

            RuleFor(c => c.IconUrl)
                .NotEmpty()
                .WithMessage("La categoria debe contener la fuente del icono que la representa.")
                .When(c => c.IconUrl!=null);
        
    }
    }
}
