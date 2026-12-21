using Application.Features.Auctions.Commands;
using FluentValidation;


namespace Application.Features.Auctions.Validators
{
    public class CreateAuctionCommandValidator : AbstractValidator<CreateAuctionCommand>
    {
        public CreateAuctionCommandValidator() 
        {
            RuleFor(x => x.Title)
                 .NotEmpty()
                 .WithMessage("El titulo es obligatorio.")
                 .Length(3, 200)
                 .WithMessage("El titulo debe tener entre 3 y 200 caracteres.");

            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage("La descripcion es obligatoria.")
                .Length(3, 500)
                .WithMessage("La descripcion debe tener entre 3 y 500 caracteres.");

            RuleFor(x => x.BasePrice)
                .GreaterThan(0)
                .WithMessage("El precio base debe ser mayor a 0.");

            RuleFor(x => x.MinimumIncrement)
                .GreaterThan(0)
                .WithMessage("El incremento minimo debe ser mayor a 0.");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0)
                .WithMessage("Debe seleccionar una categoria");

            RuleFor(x => x.StartDate)
                .NotEmpty()
                .WithMessage("La fecha de inicio es obligatoria.")
                .GreaterThanOrEqualTo(DateTime.UtcNow.AddMinutes(-5))
                .WithMessage("La fecha de inicio no puede ser en el pasado.")
                .LessThanOrEqualTo(DateTime.UtcNow.AddDays(7))
                .WithMessage("La fecha de inicio debe ser dentro de los proximos 7 dias.");

            RuleFor(x => x.FinishDate)
                .NotEmpty()
                .WithMessage("La fecha de fin es obligatoria.")
                .GreaterThan(x => x.StartDate)
                .WithMessage("La fecha de fin debe ser posterior a la fecha de inicio.");

            RuleFor(x => x.image)
                .NotNull()
                .WithMessage("La imagen es obligatoria")
                .Must(image => image==null || image.CanRead )
                .WithMessage("La imagen debe permitir lectura")
                .Must(image=> image==null || image.CanSeek&&image.Length>0)
                .WithMessage("La imagen no puede estar vacia");

            RuleFor(x => x.filename)
                .NotEmpty()
                .WithMessage("El nombre de la imagen es obligatorio");

            RuleFor(x => x.contentType)
               .NotEmpty()
               .WithMessage("El contenifo de la imagen es obligatorio");
        }
    }
}
