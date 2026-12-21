using Application.DTOs.Auction;
using MediatR;


namespace Application.Features.Auctions.Queries
{
    public record GetAuctionsForHomeQuery() : IRequest<List<AuctionDto?>>;
}
