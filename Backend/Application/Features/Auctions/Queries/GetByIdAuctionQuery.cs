using Application.DTOs.Auction;
using MediatR;

namespace Application.Features.Auctions.Queries
{
    public record GetByIdAuctionQuery(int AuctionId) : IRequest<AuctionDto?>;

}
