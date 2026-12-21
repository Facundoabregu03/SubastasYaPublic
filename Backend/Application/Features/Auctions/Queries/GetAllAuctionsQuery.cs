using Application.DTOs.Auction;
using MediatR;


namespace Application.Features.Auctions.Queries
{
    public record GetAllAuctionsQuery() : IRequest<ICollection<AuctionDto?>>;

}
