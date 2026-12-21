using MediatR;

namespace Application.Features.Auctions.Commands
{
    public record FinishAuctionCommand(int AuctionId):IRequest;
    
}
