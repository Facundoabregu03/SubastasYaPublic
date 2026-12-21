using MediatR;

namespace Application.Features.Bids.Commands
{
    public record CreateBidCommand(int AuctionId, decimal Amount):IRequest;
}
