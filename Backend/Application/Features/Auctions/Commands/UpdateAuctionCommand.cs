using MediatR;

namespace Application.Features.Auctions.Commands
{
    public record UpdateAuctionCommand(
        int AuctionId,
        string? Title,
        string? Description,
        decimal? BasePrice,
        decimal? MinimumIncrement,
        DateTime? StartDate,
        DateTime? FinishDate) : IRequest<int>;
}
