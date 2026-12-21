using MediatR;

namespace Application.Features.Auctions.Commands
{
    public record DownAuctionCommand(int AuctionId) : IRequest<int>;
}
