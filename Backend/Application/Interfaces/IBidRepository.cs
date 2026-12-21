

using Domain.Entities;

namespace Application.Interfaces
{
    public interface IBidRepository
    {
        public Task AddBidAsync(Bid bid, List<TransactionLedger> transaction, List<Wallet> wallets, Auction auction, CancellationToken ct);
        public Task<Bid?> GetHighestBidByAuctionId(int auctionId, CancellationToken ct);

        public Task<List<Bid>> GetBidsByAuctionId(int auctionId, CancellationToken ct);
        public Task<List<Bid>> GetBidsByUserId(int userId, CancellationToken ct);

        Task<List<int>> GetIdByUserParticipatedInAuctions(int auctionId, CancellationToken ct);
    }
}
