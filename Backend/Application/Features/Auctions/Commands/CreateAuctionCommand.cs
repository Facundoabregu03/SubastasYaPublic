using MediatR;

namespace Application.Features.Auctions.Commands
{
    public record CreateAuctionCommand(string Title,
        string Description,
        decimal BasePrice,
        decimal MinimumIncrement,
        DateTime StartDate,
        DateTime FinishDate,
        int CategoryId,
        Stream image,
        string filename,
        string contentType) :IRequest<int>;
}
