using MediatR;


namespace Application.Features.Auctions.Commands
{
    public record ActivateAuctionCommand(int AuctionId): IRequest;
}
