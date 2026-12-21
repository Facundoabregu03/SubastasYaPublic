using Application.DTOs.Auction;
using MediatR;


namespace Application.Features.Auctions.Queries
{
    public record GetAuctionsQuery(
        string? Title,
        string? Status,
        int? CategoryId,
        decimal? MinPrice,
        decimal? MaxPrice,
        string? Order,
        int Page=1,
        int PageSize = 12
        ) :IRequest<PagedResult<AuctionCardFilterModel>>;
    public record PagedResult<T>(List<T> Items, int TotalCount, int Page, int PageSize);
}
