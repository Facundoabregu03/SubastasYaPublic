using FluentValidation;


namespace Application.Features.Bids.Commands
{
    public class CreateBidCommandValidator : AbstractValidator<CreateBidCommand>
    {
        public CreateBidCommandValidator()
        {
            RuleFor(p => p.AuctionId)
                .GreaterThan(0)
                .WithMessage("El id de la puja debe ser mayor a cero")
                .NotNull()
                .WithMessage("El campo debe contener un id para asociar a la subasta");

            RuleFor(p => p.Amount)
               .GreaterThan(0)
               .WithMessage("El monto ingresado debe ser mayor a cero");

        }
    }
}
