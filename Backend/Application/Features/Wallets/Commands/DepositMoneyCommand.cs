using MediatR;

namespace Application.Features.Wallets.Commands
{
    public record DepositMoneyCommand(decimal Amount):IRequest;
}
