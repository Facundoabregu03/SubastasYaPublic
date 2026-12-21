using Application.DTOs.Bid;
using MediatR;


namespace Application.Features.Bids.Queries
{
    public record GetBidsByUserIdQuery() : IRequest<List<BidTrackingDto>>;

}
