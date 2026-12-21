using Application.DTOs.Bid;
using MediatR;


namespace Application.Features.Bids.Queries
{
    public record GetBidsByAuctionIdQuery(int AuctionId) : IRequest<List<BidDto>>;
}
