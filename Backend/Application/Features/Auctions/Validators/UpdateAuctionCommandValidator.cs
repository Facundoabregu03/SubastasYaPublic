using Application.Features.Auctions.Commands;
using FluentValidation;


namespace Application.Features.Auctions.Validators
{
    public class UpdateAuctionCommandValidator : AbstractValidator<UpdateAuctionCommand>
    {
        public UpdateAuctionCommandValidator() 
        {
            RuleFor(x => x.AuctionId).GreaterThan(0).WithMessage("La subasta requerida debe ser valida");

            RuleFor(x => x.Title)
                     .Length(3, 200)
                     .WithMessage("El titulo debe tener entre 3 y 200 caracteres.").When(x=>x.Title!=null);

            RuleFor(x => x.Description)
                .Length(3, 500)
                .WithMessage("La descripcion debe tener entre 3 y 500 caracteres.").When(x => x.Description!=null);

            RuleFor(x => x.BasePrice)
                .GreaterThan(0)
                .WithMessage("El precio base debe ser mayor a 0.").When(x => x.BasePrice.HasValue);

            RuleFor(x => x.MinimumIncrement)
                .GreaterThan(0)
                .WithMessage("El incremento minimo debe ser mayor a 0.").When(x => x.MinimumIncrement.HasValue);


            RuleFor(x => x.StartDate)
                .GreaterThanOrEqualTo(DateTime.UtcNow.AddMinutes(-5))
                .WithMessage("La fecha de inicio no puede ser en el pasado.")
                .LessThanOrEqualTo(DateTime.UtcNow.AddDays(7))
                .WithMessage("La fecha de inicio debe ser dentro de los proximos 7 dias.").When(x => x.StartDate.HasValue);

            RuleFor(x => x.FinishDate)
                .GreaterThan(x => x.StartDate)
                .WithMessage("La fecha de fin debe ser posterior a la fecha de inicio.").When(x => x.FinishDate.HasValue && x.FinishDate.HasValue);
        }
    }
}
